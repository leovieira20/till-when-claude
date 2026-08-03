import type { BoardTask, Project, TaskLinkType, TaskStatus } from '../api/types'

interface TaskCardProps {
  task: BoardTask
  linkedTasks: Array<{ task: BoardTask; project: Project | undefined; linkType: TaskLinkType }>
  busy: boolean
  glowing: boolean
  onHover: (taskId: string | null) => void
  onMove: (taskId: string, status: TaskStatus) => void
  onComplete: (taskId: string) => void
  onRemove: (taskId: string) => void
  onLink: (task: BoardTask) => void
  onUnlink: (taskId: string, linkedTaskId: string) => void
  onBlock: (task: BoardTask) => void
  onCancelTask: (taskId: string) => void
  onStart: (taskId: string) => void
}

const LINK_TYPE_LABEL: Record<TaskLinkType, string> = {
  Predecessor: '← Predecessor',
  Successor: '→ Successor',
}

function MoveForwardIcon() {
  return (
    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
      <line x1="5" y1="12" x2="19" y2="12" />
      <polyline points="12 5 19 12 12 19" />
    </svg>
  )
}

function MoveBackIcon() {
  return (
    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
      <line x1="19" y1="12" x2="5" y2="12" />
      <polyline points="12 5 5 12 12 19" />
    </svg>
  )
}

function CompleteIcon() {
  return (
    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
      <polyline points="20 6 9 17 4 12" />
    </svg>
  )
}

function LinkIcon() {
  return (
    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
      <path d="M10 13a5 5 0 0 0 7.54.54l3-3a5 5 0 0 0-7.07-7.07l-1.72 1.71" />
      <path d="M14 11a5 5 0 0 0-7.54-.54l-3 3a5 5 0 0 0 7.07 7.07l1.71-1.71" />
    </svg>
  )
}

function RemoveIcon() {
  return (
    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
      <polyline points="3 6 5 6 21 6" />
      <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2" />
      <line x1="10" y1="11" x2="10" y2="17" />
      <line x1="14" y1="11" x2="14" y2="17" />
    </svg>
  )
}

function BlockIcon() {
  return (
    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
      <circle cx="12" cy="12" r="10" />
      <line x1="4.93" y1="4.93" x2="19.07" y2="19.07" />
    </svg>
  )
}

function CancelIcon() {
  return (
    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
      <line x1="18" y1="6" x2="6" y2="18" />
      <line x1="6" y1="6" x2="18" y2="18" />
    </svg>
  )
}

export function TaskCard({ task, linkedTasks, busy, glowing, onHover, onMove, onComplete, onRemove, onLink, onUnlink, onBlock, onCancelTask, onStart }: TaskCardProps) {
  const isBlocked = task.status === 'Blocked'
  const otherStatus: TaskStatus = task.status === 'Backlog' ? 'InProgress' : 'Backlog'
  const moveLabel = task.status === 'Backlog' ? 'Start' : 'Back to Backlog'

  const cardClassName = [
    'board-card',
    glowing ? 'board-card-glow' : '',
    isBlocked ? 'board-card-blocked' : '',
  ]
    .filter(Boolean)
    .join(' ')

  return (
    <div
      className={cardClassName}
      onMouseEnter={() => onHover(task.taskId)}
      onMouseLeave={() => onHover(null)}
    >
      <div className="board-card-name">{task.name}</div>

      {isBlocked && task.blockedReason && (
        <div className="board-card-blocked-reason">{task.blockedReason}</div>
      )}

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
        {isBlocked ? (
          <>
            <button
              type="button"
              className="secondary icon-button"
              aria-label="Start"
              title="Start"
              disabled={busy}
              onClick={() => onStart(task.taskId)}
            >
              <MoveForwardIcon />
            </button>
            <button
              type="button"
              className="secondary icon-button"
              aria-label="Cancel"
              title="Cancel"
              disabled={busy}
              onClick={() => onCancelTask(task.taskId)}
            >
              <CancelIcon />
            </button>
          </>
        ) : (
          <>
            <button
              type="button"
              className="secondary icon-button"
              aria-label={moveLabel}
              title={moveLabel}
              disabled={busy}
              onClick={() => onMove(task.taskId, otherStatus)}
            >
              {task.status === 'Backlog' ? <MoveForwardIcon /> : <MoveBackIcon />}
            </button>
            {task.status === 'InProgress' && (
              <button
                type="button"
                className="secondary icon-button"
                aria-label="Complete"
                title="Complete"
                disabled={busy}
                onClick={() => onComplete(task.taskId)}
              >
                <CompleteIcon />
              </button>
            )}
            {task.status === 'InProgress' && (
              <button
                type="button"
                className="secondary icon-button"
                aria-label="Block"
                title="Block"
                disabled={busy}
                onClick={() => onBlock(task)}
              >
                <BlockIcon />
              </button>
            )}
          </>
        )}
        <button
          type="button"
          className="secondary icon-button"
          aria-label="Link"
          title="Link"
          disabled={busy}
          onClick={() => onLink(task)}
        >
          <LinkIcon />
        </button>
        <button
          type="button"
          className="secondary icon-button board-card-remove"
          aria-label="Remove"
          title="Remove"
          disabled={busy}
          onClick={() => onRemove(task.taskId)}
        >
          <RemoveIcon />
        </button>
      </div>
    </div>
  )
}
