import { useState } from 'react'
import type { BoardTask, Project, TaskLinkType, TaskStatus } from '../api/types'
import { TaskCard } from './TaskCard'

interface ProjectColumnProps {
  project: Project
  backlogTasks: BoardTask[]
  inProgressTasks: BoardTask[]
  resolveLinkedTasks: (task: BoardTask) => Array<{ task: BoardTask; project: Project | undefined; linkType: TaskLinkType }>
  busyTaskIds: Set<string>
  glowingTaskIds: Set<string>
  onHoverTask: (taskId: string | null) => void
  onAddTask: (projectId: string, status: TaskStatus, name: string) => void
  onMove: (taskId: string, status: TaskStatus) => void
  onComplete: (taskId: string) => void
  onRemove: (taskId: string) => void
  onLink: (task: BoardTask) => void
  onUnlink: (taskId: string, linkedTaskId: string) => void
  onBlock: (task: BoardTask) => void
  onCancelTask: (taskId: string) => void
  onStart: (taskId: string) => void
}

function AddItemForm({ onAdd }: { onAdd: (name: string) => void }) {
  const [name, setName] = useState('')

  function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const trimmed = name.trim()
    if (!trimmed) {
      return
    }
    onAdd(trimmed)
    setName('')
  }

  return (
    <form className="add-item-row" onSubmit={handleSubmit}>
      <input
        type="text"
        placeholder="+ Add item"
        value={name}
        onChange={(event) => setName(event.target.value)}
      />
      <button type="submit" className="secondary add-item-submit" disabled={!name.trim()}>
        Add
      </button>
    </form>
  )
}

export function ProjectColumn({
  project,
  backlogTasks,
  inProgressTasks,
  resolveLinkedTasks,
  busyTaskIds,
  glowingTaskIds,
  onHoverTask,
  onAddTask,
  onMove,
  onComplete,
  onRemove,
  onLink,
  onUnlink,
  onBlock,
  onCancelTask,
  onStart,
}: ProjectColumnProps) {
  return (
    <div className="board-column">
      <div className="board-column-header">{project.name}</div>

      <div className="board-section">
        <div className="board-section-title">In Progress</div>
        {inProgressTasks.map((task) => (
          <TaskCard
            key={task.taskId}
            task={task}
            linkedTasks={resolveLinkedTasks(task)}
            busy={busyTaskIds.has(task.taskId)}
            glowing={glowingTaskIds.has(task.taskId)}
            onHover={onHoverTask}
            onMove={onMove}
            onComplete={onComplete}
            onRemove={onRemove}
            onLink={onLink}
            onUnlink={onUnlink}
            onBlock={onBlock}
            onCancelTask={onCancelTask}
            onStart={onStart}
          />
        ))}
        <AddItemForm onAdd={(name) => onAddTask(project.projectId, 'InProgress', name)} />
      </div>

      <div className="board-section">
        <div className="board-section-title">Backlog</div>
        {backlogTasks.map((task) => (
          <TaskCard
            key={task.taskId}
            task={task}
            linkedTasks={resolveLinkedTasks(task)}
            busy={busyTaskIds.has(task.taskId)}
            glowing={glowingTaskIds.has(task.taskId)}
            onHover={onHoverTask}
            onMove={onMove}
            onComplete={onComplete}
            onRemove={onRemove}
            onLink={onLink}
            onUnlink={onUnlink}
            onBlock={onBlock}
            onCancelTask={onCancelTask}
            onStart={onStart}
          />
        ))}
        <AddItemForm onAdd={(name) => onAddTask(project.projectId, 'Backlog', name)} />
      </div>
    </div>
  )
}
