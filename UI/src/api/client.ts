import type {
  AllowanceSettingsResult,
  CreateTaskRequest,
  CreateTaskResponse,
  TaskAllowanceQueueResult,
  UpdateAllowanceSettingsRequest,
  UpdateAllowanceSettingsResponse,
  UpdateTaskRequest,
  UpdateTaskResponse,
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
