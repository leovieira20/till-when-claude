import type { BoardTask, Project, TaskStatus } from '../api/types'

interface TaskCardProps {
  task: BoardTask
  linkedTasks: Array<{ task: BoardTask; project: Project | undefined }>
  busy: boolean
  onMove: (taskId: string, status: TaskStatus) => void
  onRemove: (taskId: string) => void
  onLink: (task: BoardTask) => void
  onUnlink: (taskId: string, linkedTaskId: string) => void
}

export function TaskCard({ task, linkedTasks, busy, onMove, onRemove, onLink, onUnlink }: TaskCardProps) {
  const otherStatus: TaskStatus = task.status === 'Backlog' ? 'InProgress' : 'Backlog'
  const moveLabel = task.status === 'Backlog' ? 'Start →' : '← Backlog'

  return (
    <div className="board-card">
      <div className="board-card-name">{task.name}</div>

      {linkedTasks.length > 0 && (
        <div className="board-card-links">
          {linkedTasks.map(({ task: linked, project: linkedProject }) => (
            <span key={linked.taskId} className="board-link-chip">
              🔗 {linked.name}
              {linkedProject && <span className="board-link-project"> ({linkedProject.name})</span>}
              <button
                type="button"
                className="board-link-remove"
                title="Unlink"
                disabled={busy}
                onClick={() => onUnlink(task.taskId, linked.taskId)}
              >
                ×
              </button>
            </span>
          ))}
        </div>
      )}

      <div className="board-card-actions">
        <button type="button" className="secondary" disabled={busy} onClick={() => onMove(task.taskId, otherStatus)}>
          {moveLabel}
        </button>
        <button type="button" className="secondary" disabled={busy} onClick={() => onLink(task)}>
          Link
        </button>
        <button type="button" className="secondary board-card-remove" disabled={busy} onClick={() => onRemove(task.taskId)}>
          Remove
        </button>
      </div>
    </div>
  )
}
