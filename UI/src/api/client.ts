import type {
  AllowanceSettingsResult,
  CreateBoardTaskRequest,
  CreateBoardTaskResponse,
  CreateProjectRequest,
  CreateProjectResponse,
  CreateTaskRequest,
  CreateTaskResponse,
  GetBoardTasksResult,
  GetProjectsResult,
  TaskAllowanceQueueResult,
  TaskDetailsResult,
  TaskLinkType,
  TaskStatus,
  UpdateAllowanceSettingsRequest,
  UpdateAllowanceSettingsResponse,
  UpdateTaskRequest,
  UpdateTaskResponse,
  UpdateTaskStatusResponse,
} from './types'

const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL as string | undefined) ?? 'http://localhost:5000'

async function apiFetch<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...init,
  })

  if (!response.ok) {
    throw new Error(`Request to ${path} failed with status ${response.status}`)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}

export function createTask(request: CreateTaskRequest): Promise<CreateTaskResponse> {
  return apiFetch<CreateTaskResponse>('/tasks', {
    method: 'POST',
    body: JSON.stringify(request),
  })
}

export function updateTask(taskId: string, request: UpdateTaskRequest): Promise<UpdateTaskResponse> {
  return apiFetch<UpdateTaskResponse>(`/tasks/${taskId}`, {
    method: 'PUT',
    body: JSON.stringify(request),
  })
}

export function completeTask(taskId: string): Promise<void> {
  return apiFetch<void>(`/tasks/${taskId}/complete`, {
    method: 'POST',
    body: '{}',
  })
}

export function getTaskAllowanceQueue(): Promise<TaskAllowanceQueueResult> {
  return apiFetch<TaskAllowanceQueueResult>('/task-allowance-queue')
}

export function getAllowanceSettings(): Promise<AllowanceSettingsResult> {
  return apiFetch<AllowanceSettingsResult>('/allowance-settings')
}

export function updateAllowanceSettings(request: UpdateAllowanceSettingsRequest): Promise<UpdateAllowanceSettingsResponse> {
  return apiFetch<UpdateAllowanceSettingsResponse>('/allowance-settings', {
    method: 'PUT',
    body: JSON.stringify(request),
  })
}

export function getProjects(): Promise<GetProjectsResult> {
  return apiFetch<GetProjectsResult>('/projects')
}

export function createProject(request: CreateProjectRequest): Promise<CreateProjectResponse> {
  return apiFetch<CreateProjectResponse>('/projects', {
    method: 'POST',
    body: JSON.stringify(request),
  })
}

export function deleteProject(projectId: string): Promise<void> {
  return apiFetch<void>(`/projects/${projectId}`, {
    method: 'DELETE',
  })
}

export function getBoardTasks(): Promise<GetBoardTasksResult> {
  return apiFetch<GetBoardTasksResult>('/tasks')
}

export function createBoardTask(request: CreateBoardTaskRequest): Promise<CreateBoardTaskResponse> {
  return apiFetch<CreateBoardTaskResponse>('/tasks', {
    method: 'POST',
    body: JSON.stringify(request),
  })
}

export function updateTaskStatus(taskId: string, status: TaskStatus, blockedReason?: string): Promise<UpdateTaskStatusResponse> {
  return apiFetch<UpdateTaskStatusResponse>(`/tasks/${taskId}/status`, {
    method: 'PUT',
    body: JSON.stringify({ id: taskId, status, blockedReason }),
  })
}

export function archiveTask(taskId: string): Promise<void> {
  return apiFetch<void>(`/tasks/${taskId}/archive`, {
    method: 'POST',
    body: '{}',
  })
}

export function linkTasks(taskId: string, linkedTaskId: string, linkType: TaskLinkType): Promise<void> {
  return apiFetch<void>(`/tasks/${taskId}/links`, {
    method: 'POST',
    body: JSON.stringify({ id: taskId, linkedTaskId, linkType }),
  })
}

export function unlinkTasks(taskId: string, linkedTaskId: string): Promise<void> {
  return apiFetch<void>(`/tasks/${taskId}/links/${linkedTaskId}`, {
    method: 'DELETE',
  })
}

export function getTaskDetails(taskId: string): Promise<TaskDetailsResult> {
  return apiFetch<TaskDetailsResult>(`/tasks/${taskId}`)
}
