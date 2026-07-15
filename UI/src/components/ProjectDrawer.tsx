import { useEffect, useRef, useState } from 'react'
import type { Project } from '../api/types'

interface ProjectDrawerProps {
  open: boolean
  projects: Project[]
  visibleProjectIds: Set<string>
  onToggleProject: (projectId: string) => void
  onSelectAll: () => void
  onClose: () => void
  onCreateProject: (name: string) => void
  creatingProject: boolean
}

export function ProjectDrawer({
  open,
  projects,
  visibleProjectIds,
  onToggleProject,
  onSelectAll,
  onClose,
  onCreateProject,
  creatingProject,
}: ProjectDrawerProps) {
  const [newProjectName, setNewProjectName] = useState('')
  const newProjectInputRef = useRef<HTMLInputElement>(null)
  const wasCreatingProjectRef = useRef(false)

  useEffect(() => {
    if (wasCreatingProjectRef.current && !creatingProject) {
      newProjectInputRef.current?.focus()
    }
    wasCreatingProjectRef.current = creatingProject
  }, [creatingProject])

  if (!open) {
    return null
  }

  function handleCreateSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const name = newProjectName.trim()
    if (!name) {
      return
    }
    onCreateProject(name)
    setNewProjectName('')
  }

  return (
    <div className="drawer-overlay" onClick={onClose}>
      <div className="drawer" onClick={(event) => event.stopPropagation()}>
        <div className="drawer-header">
          <h2>Projects</h2>
          <button type="button" className="secondary" onClick={onClose}>
            Close
          </button>
        </div>

        <div className="drawer-actions">
          <button type="button" className="secondary" onClick={onSelectAll} disabled={projects.length === 0}>
            Select all
          </button>
        </div>

        <ul className="drawer-list">
          {projects.length === 0 && <p>No projects yet.</p>}
          {projects.map((project) => (
            <li key={project.projectId} className="drawer-item">
              <label>
                <input
                  type="checkbox"
                  checked={visibleProjectIds.has(project.projectId)}
                  onChange={() => onToggleProject(project.projectId)}
                />
                {project.name}
              </label>
            </li>
          ))}
        </ul>

        <form className="drawer-create-form" onSubmit={handleCreateSubmit}>
          <input
            ref={newProjectInputRef}
            type="text"
            placeholder="New project name"
            value={newProjectName}
            onChange={(event) => setNewProjectName(event.target.value)}
            disabled={creatingProject}
          />
          <button type="submit" disabled={creatingProject || !newProjectName.trim()}>
            {creatingProject ? 'Adding…' : 'Add project'}
          </button>
        </form>
      </div>
    </div>
  )
}
