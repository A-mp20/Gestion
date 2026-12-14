import type {
  ProjectDetailResponse,
  ProjectSummary,
  TaskStatusItem,
} from "../types/project";

const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5164";

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${API_URL}${path}`, {
    headers: { "Content-Type": "application/json", ...(init?.headers || {}) },
    ...init,
  });

  if (!res.ok) {
    throw new Error(`Error HTTP ${res.status} al consultar ${path}`);
  }

  return res.json() as Promise<T>;
}

export const projectsApi = {
  getSummaries(): Promise<ProjectSummary[]> {
    return request<ProjectSummary[]>("/api/projects");
  },

  getDetail(id: string): Promise<ProjectDetailResponse> {
    return request<ProjectDetailResponse>(`/api/projects/${id}`);
  },

  createProject(payload: {
    code: string;
    name: string;
    description?: string;
    targetEndDate?: string | null;
    dailyTeamCapacityHours?: number;
  }): Promise<ProjectSummary> {
    return request<ProjectSummary>("/api/projects", {
      method: "POST",
      body: JSON.stringify(payload),
    });
  },

  createTask(
    projectId: string,
    payload: {
      title: string;
      status: TaskStatusItem;
      assignedMemberName: string | null;
      estimatedHours: number;
      completionPercentage: number;
    }
  ): Promise<unknown> {
    return request(`/api/projects/${projectId}/tasks`, {
      method: "POST",
      body: JSON.stringify(payload),
    });
  },

  updateTask(
    projectId: string,
    taskId: string,
    payload: { status: TaskStatusItem; completionPercentage: number }
  ): Promise<unknown> {
    return request(`/api/projects/${projectId}/tasks/${taskId}`, {
      method: "PATCH",
      body: JSON.stringify(payload),
    });
  },

  createNote(
    projectId: string,
    payload: { author: string; content: string }
  ): Promise<unknown> {
    return request(`/api/projects/${projectId}/notes`, {
      method: "POST",
      body: JSON.stringify(payload),
    });
  },

  createMember(
    projectId: string,
    payload: { fullName: string; role: string; dailyHoursAllocation: number }
  ): Promise<unknown> {
    return request(`/api/projects/${projectId}/members`, {
      method: "POST",
      body: JSON.stringify(payload),
    });
  },

  createLink(
    projectId: string,
    payload: {
      targetProjectCode: string;
      relationType: string;
      endpointOrReference: string | null;
    }
  ): Promise<unknown> {
    return request(`/api/projects/${projectId}/links`, {
      method: "POST",
      body: JSON.stringify(payload),
    });
  },
};