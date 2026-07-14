import { NavLink, Route, Routes } from 'react-router-dom'
import './App.css'
import { BoardPage } from './pages/BoardPage'
import { CreateTaskPage } from './pages/CreateTaskPage'
import { SettingsPage } from './pages/SettingsPage'
import { TaskQueuePage } from './pages/TaskQueuePage'

function App() {
  return (
    <div className="app">
      <header className="app-header">
        <h1 className="app-title">TillWhen</h1>
        <nav>
          <NavLink to="/" end>
            Task Queue
          </NavLink>
          <NavLink to="/create">Create Task</NavLink>
          <NavLink to="/board">Board</NavLink>
          <NavLink to="/settings">Settings</NavLink>
        </nav>
      </header>

      <main>
        <Routes>
          <Route path="/" element={<TaskQueuePage />} />
          <Route path="/create" element={<CreateTaskPage />} />
          <Route path="/board" element={<BoardPage />} />
          <Route path="/settings" element={<SettingsPage />} />
        </Routes>
      </main>
    </div>
  )
}

export default App
