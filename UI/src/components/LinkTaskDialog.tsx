import { useState } from 'react'
import type { BoardTask, Project } from '../api/types'

interface LinkTaskDialogProps {
  task: BoardTask
  candidates: Array<{ task: BoardTask; project: Project | undefined }>
  onLink: (linkedTaskId: string) => void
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
            <li key={candidate.taskId}>
              <button type="button" disabled={linking} onClick={() => onLink(candidate.taskId)}>
                <span className="task-name">{candidate.name}</span>
                {project && <span className="task-hours">{project.name}</span>}
              </button>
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
