export type ProjectStatus = "Planned" | "InProgress" | "AtRisk" | "Completed";
export type TaskStatusItem = "Todo" | "InProgress" | "Blocked" | "Done";

export interface ProjectSummary {
  id: string;
  code: string;
  name: string;
  status: ProjectStatus;
  progressPercentage: number;
  remainingHours: number;
  estimatedCompletionDate: string | null;
  membersCount: number;
  tasksCount: number;
  notesCount: number;
  linkedProjectsCount: number;
}

export interface ProjectMember {
  id: string;
  fullName: string;
  role: string;
  dailyHoursAllocation: number;
}

export interface TaskItem {
  id: string;
  projectId: string;
  title: string;
  status: TaskStatusItem;
  assignedMemberName?: string | null;
  estimatedHours: number;
  completionPercentage: number;
}

export interface ProjectNote {
  id: string;
  projectId: string;
  author: string;
  content: string;
  createdAt: string;
}

export interface LinkedProject {
  id: string;
  targetProjectCode: string;
  relationType: string;
  endpointOrReference?: string | null;
}

export interface ProjectDetailResponse {
  project: {
    id: string;
    code: string;
    name: string;
    description: string;
    status: ProjectStatus;
    members: ProjectMember[];
    tasks: TaskItem[];
    notes: ProjectNote[];
    linkedProjects: LinkedProject[];
  };
  summary: ProjectSummary;
}