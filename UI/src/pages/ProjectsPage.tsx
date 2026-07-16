import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { deleteProject, getProjects } from '../api/client'
import type { Project } from '../api/types'

export function ProjectsPage() {
  const navigate = useNavigate()
  const [projects, setProjects] = useState<Project[]>([])
  const [error, setError] = useState<string | null>(null)
  const [deletingProjectId, setDeletingProjectId] = useState<string | null>(null)

  useEffect(() => {
    getProjects()
      .then((result) => setProjects(result.projects))
      .catch(() => setError('Failed to load projects.'))
  }, [])

  async function handleDelete(projectId: string) {
    setDeletingProjectId(projectId)

    try {
      await deleteProject(projectId)
      setProjects((current) => current.filter((p) => p.projectId !== projectId))
    } catch {
      setError('Failed to delete the project.')
    } finally {
      setDeletingProjectId(null)
    }
  }

  return (
    <section>
      <div className="page-header">
        <h1>Projects</h1>
      </div>

      {error && <p className="error">{error}</p>}

      {projects.length === 0 && <p>No projects yet.</p>}

      <div className="queue-group">
        <ul>
          {projects.map((project) => (
            <li
              key={project.projectId}
              className="clickable"
              onClick={() => navigate(`/projects/${project.projectId}`)}
            >
              <span className="task-name">{project.name}</span>
              <button
                type="button"
                className="icon-button project-delete-button"
                onClick={(event) => {
                  event.stopPropagation()
                  handleDelete(project.projectId)
                }}
                disabled={deletingProjectId === project.projectId}
                aria-label={`Delete ${project.name}`}
                title="Delete project"
              >
                <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                  <polyline points="3 6 5 6 21 6" />
                  <path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6" />
                  <path d="M10 11v6" />
                  <path d="M14 11v6" />
                  <path d="M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2" />
                </svg>
              </button>
            </li>
          ))}
        </ul>
      </div>
    </section>
  )
}
