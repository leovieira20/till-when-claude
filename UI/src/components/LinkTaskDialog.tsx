import { useState } from 'react'
import type { BoardTask, Project, TaskLinkType } from '../api/types'

interface LinkTaskDialogProps {
  task: BoardTask
  candidates: Array<{ task: BoardTask; project: Project | undefined }>
  onLink: (linkedTaskId: string, linkType: TaskLinkType) => void
  onClose: () => void
  linking: boolean
}

export function LinkTaskDialog({ task, candidates, onLink, onClose, linking }: LinkTaskDialogProps) {
  const [search, setSearch] = useState('')

  const filtered = candidates.filter(({ task: candidate, project }) => {
    const haystack = `${candidate.name} ${project?.name ?? ''}`.toLowerCase()
    return haystack.includes(search.trim().toLowerCase())
  })

  return (
    <div className="dialog-overlay" onClick={onClose}>
      <div className="dialog" onClick={(event) => event.stopPropagation()}>
        <h2>Link "{task.name}" to…</h2>

        <input
          type="text"
          placeholder="Search items…"
          value={search}
          onChange={(event) => setSearch(event.target.value)}
          autoFocus
        />

        <ul className="link-candidate-list">
          {filtered.length === 0 && <p>No matching items.</p>}
          {filtered.map(({ task: candidate, project }) => (
            <li key={candidate.taskId} className="link-candidate-row">
              <span className="link-candidate-info">
                <span className="task-name">{candidate.name}</span>
                {project && <span className="task-hours">{project.name}</span>}
              </span>
              <span className="link-candidate-actions">
                <button
                  type="button"
                  className="secondary"
                  disabled={linking}
                  title={`"${candidate.name}" is a predecessor of "${task.name}"`}
                  onClick={() => onLink(candidate.taskId, 'Predecessor')}
                >
                  Predecessor
                </button>
                <button
                  type="button"
                  className="secondary"
                  disabled={linking}
                  title={`"${candidate.name}" is a successor of "${task.name}"`}
                  onClick={() => onLink(candidate.taskId, 'Successor')}
                >
                  Successor
                </button>
              </span>
            </li>
          ))}
        </ul>

        <div className="dialog-actions">
          <button type="button" className="secondary" onClick={onClose}>
            Close
          </button>
        </div>
      </div>
    </div>
  )
}
