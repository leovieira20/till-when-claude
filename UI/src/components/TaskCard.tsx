import type { BoardTask, Project, TaskLinkType, TaskStatus } from '../api/types'

interface TaskCardProps {
  task: BoardTask
  linkedTasks: Array<{ task: BoardTask; project: Project | undefined; linkType: TaskLinkType }>
  busy: boolean
  glowing: boolean
  onHover: (taskId: string | null) => void
  onMove: (taskId: string, status: TaskStatus) => void
  onRemove: (taskId: string) => void
  onLink: (task: BoardTask) => void
  onUnlink: (taskId: string, linkedTaskId: string) => void
}

const LINK_TYPE_LABEL: Record<TaskLinkType, string> = {
  Predecessor: '← Predecessor',
  Successor: '→ Successor',
}

export function TaskCard({ task, linkedTasks, busy, glowing, onHover, onMove, onRemove, onLink, onUnlink }: TaskCardProps) {
  const otherStatus: TaskStatus = task.status === 'Backlog' ? 'InProgress' : 'Backlog'
  const moveLabel = task.status === 'Backlog' ? 'Start →' : '← Backlog'

  return (
    <div
      className={glowing ? 'board-card board-card-glow' : 'board-card'}
      onMouseEnter={() => onHover(task.taskId)}
      onMouseLeave={() => onHover(null)}
    >
      <div className="board-card-name">{task.name}</div>

      {linkedTasks.length > 0 && (
        <div className="board-card-links">
          {linkedTasks.map(({ task: linked, project: linkedProject, linkType }) => (
            <span key={linked.taskId} className="board-link-chip">
              {LINK_TYPE_LABEL[linkType]}: {linked.name}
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
