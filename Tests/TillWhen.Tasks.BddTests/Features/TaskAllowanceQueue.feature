Feature: Task Allowance Queue
  As a user
  I want to see pending task allowances grouped by the day they were created
  So that I can plan how to spend my time

Scenario: Tasks created today are grouped together in the queue
  Given the following tasks have been created today
    | Name           | EstimateHours | AllowanceHours |
    | Write proposal | 4             | 2              |
    | Review PR      | 1             | 1              |
  When I view the task allowance queue
  Then the queue contains a group for today with the following tasks
    | Name           | EstimateHours | AllowanceHours |
    | Write proposal | 4             | 2              |
    | Review PR      | 1             | 1              |

Scenario: Completed tasks no longer appear in the queue
  Given a task named "Write proposal" exists with an estimate of 4 hours and an allowance of 2 hours
  And the task "Write proposal" has already been completed
  When I view the task allowance queue
  Then the task allowance queue does not contain a task named "Write proposal"

Scenario: Tasks in the queue are ordered by priority, highest first
  Given the following tasks have been created today
    | Name        | EstimateHours | AllowanceHours | Priority |
    | Low task    | 1             | 1               | 1        |
    | High task   | 1             | 1               | 5        |
    | Medium task | 1             | 1               | 3        |
  When I view the task allowance queue
  Then the task allowance queue lists the following tasks in order
    | Name        |
    | High task   |
    | Medium task |
    | Low task    |

@notInParallel
Scenario: Tasks that exceed the daily allowance limit are split across days
  Given the daily allowance limit is 8 hours
  And the following tasks have been created today
    | Name          | EstimateHours | AllowanceHours | Priority |
    | Morning task  | 6             | 6               | 1000     |
    | Overflow task | 4             | 4               | 999      |
  When I view the task allowance queue
  Then the task allowance queue schedules the following task allowances
    | Name          | Day      | AllowanceHours |
    | Morning task  | Today    | 6              |
    | Overflow task | Today    | 2              |
    | Overflow task | Tomorrow | 2              |

@notInParallel
Scenario: A task whose estimate exceeds its allowance is split across consecutive days
  Given the daily allowance limit is 8 hours
  When I create a task named "Big task" with an estimate of 12 hours and an allowance of 8 hours
  Then the task allowance queue schedules the following task allowances
    | Name     | Day      | AllowanceHours |
    | Big task | Today    | 8              |
    | Big task | Tomorrow | 4              |

@notInParallel
Scenario: A task whose allowance is smaller than its estimate gets one allowance per day
  Given the daily allowance limit is 8 hours
  When I create a task named "Small chunks task" with an estimate of 8 hours and an allowance of 2 hours
  Then the task allowance queue schedules the following task allowances
    | Name              | Day      | AllowanceHours |
    | Small chunks task | Today    | 2              |
    | Small chunks task | Tomorrow | 2              |
    | Small chunks task | In 2 days | 2             |
    | Small chunks task | In 3 days | 2             |

@notInParallel
Scenario: A higher priority task displaces and splits an already scheduled task
  Given the daily allowance limit is 8 hours
  And the following tasks have been created today
    | Name          | EstimateHours | AllowanceHours | Priority |
    | Existing task | 6             | 6               | 0        |
  When I create a task named "New task" with an estimate of 6 hours, an allowance of 6 hours and a priority of 1
  Then the task allowance queue schedules the following task allowances
    | Name          | Day      | AllowanceHours |
    | New task      | Today    | 6              |
    | Existing task | Today    | 2              |
    | Existing task | Tomorrow | 4              |
