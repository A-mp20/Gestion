import { ref } from "vue";
import { projectsApi } from "../api/projectsApi";
import type {
  ProjectDetailResponse,
  ProjectSummary,
  TaskStatusItem,
} from "../types/project";

export function useProjects() {
  const summaries = ref<ProjectSummary[]>([]);
  const selectedDetail = ref<ProjectDetailResponse | null>(null);
  const loading = ref(true);
  const error = ref<string | null>(null);

  async function runMutation(action: () => Promise<void>) {
    error.value = null;
    try {
      await action();
    } catch (err) {
      error.value = err instanceof Error ? err.message : "Error desconocido";
    }
  }

  async function selectProject(id: string) {
    selectedDetail.value = await projectsApi.getDetail(id);
  }

  async function loadProjects(keepSelectedId?: string) {
    loading.value = true;
    error.value = null;
    try {
      const data = await projectsApi.getSummaries();
      summaries.value = data;

      const targetId = keepSelectedId || selectedDetail.value?.project.id || data[0]?.id;
      if (targetId) {
        await selectProject(targetId);
      }
    } catch (err) {
      error.value = err instanceof Error ? err.message : "Error desconocido";
    } finally {
      loading.value = false;
    }
  }

  async function addProject(payload: {
    code: string;
    name: string;
    description?: string;
  }) {
    await runMutation(async () => {
      const created = await projectsApi.createProject(payload);
      await loadProjects(created.id);
    });
  }

  async function addTask(payload: {
    title: string;
    assignedMemberName: string | null;
    estimatedHours: number;
    completionPercentage: number;
  }) {
    if (!selectedDetail.value) return;
    const projectId = selectedDetail.value.project.id;
    const status: TaskStatusItem =
      payload.completionPercentage >= 100
        ? "Done"
        : payload.completionPercentage > 0
          ? "InProgress"
          : "Todo";

    await runMutation(async () => {
      await projectsApi.createTask(projectId, {
        ...payload,
        status,
      });
      await loadProjects(projectId);
    });
  }

  async function changeTaskProgress(taskId: string, completionPercentage: number) {
    if (!selectedDetail.value) return;
    const projectId = selectedDetail.value.project.id;
    const status: TaskStatusItem =
      completionPercentage >= 100
        ? "Done"
        : completionPercentage > 0
          ? "InProgress"
          : "Todo";

    await runMutation(async () => {
      await projectsApi.updateTask(projectId, taskId, {
        status,
        completionPercentage,
      });
      await loadProjects(projectId);
    });
  }

  async function addNote(payload: { author: string; content: string }) {
    if (!selectedDetail.value) return;
    const projectId = selectedDetail.value.project.id;
    await runMutation(async () => {
      await projectsApi.createNote(projectId, payload);
      await loadProjects(projectId);
    });
  }

  async function addMember(payload: {
    fullName: string;
    role: string;
    dailyHoursAllocation: number;
  }) {
    if (!selectedDetail.value) return;
    const projectId = selectedDetail.value.project.id;
    await runMutation(async () => {
      await projectsApi.createMember(projectId, payload);
      await loadProjects(projectId);
    });
  }

  async function addLink(payload: {
    targetProjectCode: string;
    relationType: string;
    endpointOrReference: string | null;
  }) {
    if (!selectedDetail.value) return;
    const projectId = selectedDetail.value.project.id;
    await runMutation(async () => {
      await projectsApi.createLink(projectId, payload);
      await loadProjects(projectId);
    });
  }

  return {
    summaries,
    selectedDetail,
    loading,
    error,
    loadProjects,
    selectProject,
    addProject,
    addTask,
    changeTaskProgress,
    addNote,
    addMember,
    addLink,
  };
}