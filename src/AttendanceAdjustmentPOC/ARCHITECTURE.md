# Architecture Documentation

## System Architecture

### Overview
This attendance adjustment system follows a clean architecture pattern with clear separation of concerns, making it suitable for enterprise deployment.

```
┌─────────────────────────────────────────────────────┐
│                  API Layer                          │
│  (Controllers - HTTP Endpoints)                     │
└────────────────┬────────────────────────────────────┘
                 │
┌────────────────▼────────────────────────────────────┐
│               Service Layer                         │
│  (Business Logic - Workflows)                       │
└────────────────┬────────────────────────────────────┘
                 │
┌────────────────▼────────────────────────────────────┐
│              Domain Models                          │
│  (Entities - Business Rules)                        │
└────────────────┬────────────────────────────────────┘
                 │
┌────────────────▼────────────────────────────────────┐
│            Data Access Layer                        │
│  (Repository Pattern - DB Operations)               │
└─────────────────────────────────────────────────────┘
```

## Layered Architecture

### 1. API Layer (Controllers)
**Responsibility**: HTTP request handling, routing, response formatting

**Files**:
- `Controllers/AttendanceAdjustmentController.cs`
- `DTOs/AdjustmentRequestDto.cs`

**Key Features**:
- RESTful API endpoints
- Request validation
- Response formatting
- HTTP status code management
- Swagger/OpenAPI documentation

**Example**:
```csharp
[HttpPost]
public async Task<ActionResult<AdjustmentResponseDto>> SubmitAdjustmentRequest(
    [FromBody] CreateAdjustmentRequestDto request)
{
    var adjustment = await _adjustmentService.SubmitAdjustmentRequestAsync(...);
    return CreatedAtAction(...);
}
```

### 2. Service Layer
**Responsibility**: Business logic, workflows, orchestration

**Files**:
- `Services/IAttendanceAdjustmentService.cs`
- `Services/AttendanceAdjustmentService.cs`

**Key Features**:
- Workflow orchestration
- Business rule enforcement
- Transaction management
- External service integration
- Notification handling

**Example**:
```csharp
public async Task<AttendanceAdjustment> ApproveAdjustmentAsync(
    int adjustmentId, int managerId, string comments)
{
    // 1. Validate adjustment exists and is in correct state
    // 2. Update adjustment status
    // 3. Create audit log
    // 4. Apply changes to attendance record
    // 5. Send notifications
    return adjustment;
}
```

### 3. Domain Layer (Models)
**Responsibility**: Core business entities and rules

**Files**:
- `Models/AttendanceRecord.cs`
- `Models/AttendanceAdjustment.cs`
- `Models/AdjustmentAuditLog.cs`

**Key Features**:
- Entity definitions
- Business rules
- Value objects
- Enumerations
- Computed properties

**Example**:
```csharp
public class AttendanceRecord
{
    // Properties
    public bool HasMissingPunch => PunchIn == null || PunchOut == null;

    // Business rule: Calculate total hours
    public decimal CalculateTotalHours()
    {
        if (PunchIn.HasValue && PunchOut.HasValue)
            return (decimal)(PunchOut.Value - PunchIn.Value).TotalHours;
        return 0;
    }
}
```

### 4. Data Access Layer (Future)
**Responsibility**: Database operations, persistence

**Planned Implementation**:
- Repository interfaces
- Entity Framework DbContext
- Database migrations
- Query optimization
- Caching strategy

## Workflow Architecture

### Adjustment Request Workflow

```
┌──────────────┐
│   Employee   │
│   Submits    │
│  Adjustment  │
└──────┬───────┘
       │
       ▼
┌──────────────────────┐
│  Create Adjustment   │
│   Record             │
│  Status: Pending     │
└──────┬───────────────┘
       │
       ├────────────────────────┐
       │                        │
       ▼                        ▼
┌──────────────┐      ┌─────────────────┐
│ Update       │      │  Create Audit   │
│ Attendance   │      │  Log Entry      │
│ Status       │      │                 │
└──────────────┘      └─────────────────┘
       │
       ▼
┌──────────────────────┐
│  Notify Manager      │
└──────┬───────────────┘
       │
       ▼
┌──────────────────────┐
│  Manager Reviews     │
└──────┬───────────────┘
       │
       ├─────────────────────┐
       ▼                     ▼
┌──────────┐         ┌───────────┐
│ Approve  │         │  Reject   │
└────┬─────┘         └─────┬─────┘
     │                     │
     ▼                     ▼
┌──────────┐         ┌───────────┐
│  Apply   │         │ Revert    │
│ Changes  │         │ Status    │
└────┬─────┘         └─────┬─────┘
     │                     │
     ├─────────────────────┤
     │                     │
     ▼                     ▼
┌──────────────────────────┐
│   Notify Employee        │
└──────────────────────────┘
```

## Data Flow

### Request Flow

```
Client Request
    │
    ▼
[API Controller]
    │ (Validate & Transform)
    ▼
[Service Layer]
    │ (Business Logic)
    ├──► [Validation Service]
    ├──► [Notification Service]
    ├──► [Audit Service]
    │
    ▼
[Repository Layer]
    │ (Data Access)
    ▼
Database
    │
    ◄─── Response Flow ───
```

### Audit Trail Flow

```
Any Action
    │
    ▼
[Service Method]
    │
    ├──► [Create Audit Log]
    │       │
    │       ├─ User ID
    │       ├─ Action Type
    │       ├─ Timestamp
    │       ├─ Previous Values
    │       └─ New Values
    │
    ▼
[Audit Repository]
    │
    ▼
Audit Database Table
```

## Security Architecture

### Authentication & Authorization

```
┌─────────────────┐
│  API Request    │
└────────┬────────┘
         │
         ▼
┌─────────────────────┐
│ Authentication      │
│ Middleware          │
│ (JWT/OAuth)         │
└────────┬────────────┘
         │
         ▼
┌─────────────────────┐
│ Authorization       │
│ Middleware          │
│ (Role-based)        │
└────────┬────────────┘
         │
         ▼
┌─────────────────────┐
│ Controller Action   │
└─────────────────────┘
```

### Role-Based Access Control

| Role      | Permissions                                      |
|-----------|--------------------------------------------------|
| Employee  | - Submit own adjustments                        |
|           | - View own adjustment history                    |
|           | - Cancel own pending adjustments                 |
| Manager   | - All employee permissions                       |
|           | - Approve/reject team adjustments                |
|           | - View team adjustment queue                     |
|           | - View team adjustment history                   |
| HR Admin  | - All manager permissions                        |
|           | - View all adjustments                           |
|           | - Generate reports                               |
|           | - Override approvals                             |
|           | - Access audit logs                              |
| System    | - Automated detection                            |
|           | - Scheduled reports                              |
|           | - Data maintenance                               |

## Integration Architecture

### External System Integration Points

```
┌──────────────────────────────────────────┐
│    Attendance Adjustment System          │
└──┬────────┬────────┬────────┬────────┬──┘
   │        │        │        │        │
   ▼        ▼        ▼        ▼        ▼
┌─────┐ ┌──────┐ ┌──────┐ ┌──────┐ ┌──────┐
│     │ │Email │ │Payroll│ │ HR   │ │Badge│
│ DB  │ │SMS   │ │System │ │System│ │System│
└─────┘ └──────┘ └──────┘ └──────┘ └──────┘
```

### Integration Points

1. **Notification Service**
   - Email notifications
   - SMS alerts
   - Push notifications
   - In-app notifications

2. **Payroll System**
   - Timecard synchronization
   - Hour calculations
   - Overtime tracking
   - Pay period processing

3. **HR System**
   - Employee data sync
   - Department hierarchy
   - Leave management
   - Compliance reporting

4. **Badge/Access System**
   - Physical access logs
   - Badge scan verification
   - Location tracking
   - Security integration

## Scalability Architecture

### Horizontal Scaling

```
┌─────────────┐
│Load Balancer│
└──────┬──────┘
       │
   ┌───┴───┬───────┬───────┐
   │       │       │       │
   ▼       ▼       ▼       ▼
┌────┐  ┌────┐  ┌────┐  ┌────┐
│API │  │API │  │API │  │API │
│ 1  │  │ 2  │  │ 3  │  │ 4  │
└─┬──┘  └─┬──┘  └─┬──┘  └─┬──┘
  └───────┴───────┴───────┘
           │
           ▼
    ┌────────────┐
    │  Database  │
    │  Cluster   │
    └────────────┘
```

### Caching Strategy

```
Request
  │
  ▼
┌──────────────┐
│ Cache Check  │
└───┬─────┬────┘
    │     │
Hit │     │ Miss
    │     │
    ▼     ▼
┌─────┐ ┌──────────┐
│Cache│ │ Database │
└─────┘ └────┬─────┘
              │
              ▼
        ┌──────────┐
        │Update    │
        │Cache     │
        └──────────┘
```

**Cacheable Data**:
- Employee information
- Department hierarchy
- Manager assignments
- Adjustment statistics (5-minute TTL)
- Lookup data (enums, constants)

**Non-Cacheable Data**:
- Real-time adjustment status
- Pending queues
- Audit logs

## Database Architecture

### Entity Relationships

```
┌──────────────────┐
│ AttendanceRecord │
│ ────────────────│
│ PK: Id           │
│ FK: EmployeeId   │
│     WorkDate     │
│     PunchIn      │
│     PunchOut     │
│     Status       │
└────────┬─────────┘
         │ 1
         │
         │ *
         ▼
┌─────────────────────┐
│AttendanceAdjustment │
│─────────────────────│
│ PK: Id              │
│ FK: AttendanceRecId │
│ FK: EmployeeId      │
│     AdjustmentType  │
│     Status          │
│     RequestedAt     │
└────────┬────────────┘
         │ 1
         │
         │ *
         ▼
┌──────────────────┐
│AdjustmentAudit   │
│  Log             │
│──────────────────│
│ PK: Id           │
│ FK: AdjustmentId │
│     UserId       │
│     Action       │
│     Timestamp    │
└──────────────────┘
```

### Indexes

**Performance Optimization**:
```sql
-- Attendance Records
CREATE INDEX IX_AttendanceRecord_EmployeeId ON AttendanceRecord(EmployeeId)
CREATE INDEX IX_AttendanceRecord_WorkDate ON AttendanceRecord(WorkDate)
CREATE INDEX IX_AttendanceRecord_Status ON AttendanceRecord(Status)

-- Adjustments
CREATE INDEX IX_Adjustment_Status ON AttendanceAdjustment(Status)
CREATE INDEX IX_Adjustment_RequestedAt ON AttendanceAdjustment(RequestedAt)
CREATE INDEX IX_Adjustment_EmployeeId ON AttendanceAdjustment(RequestedByEmployeeId)

-- Audit Logs
CREATE INDEX IX_AuditLog_Timestamp ON AdjustmentAuditLog(Timestamp)
CREATE INDEX IX_AuditLog_AdjustmentId ON AdjustmentAuditLog(AttendanceAdjustmentId)
```

## Deployment Architecture

### Microservices Deployment (Future)

```
┌─────────────────────────────────────────┐
│           API Gateway                   │
└────┬────────┬────────┬────────┬────────┘
     │        │        │        │
     ▼        ▼        ▼        ▼
┌────────┐ ┌────────┐ ┌────────┐ ┌────────┐
│Adjust  │ │Notif   │ │Report  │ │Auth    │
│Service │ │Service │ │Service │ │Service │
└───┬────┘ └───┬────┘ └───┬────┘ └───┬────┘
    │          │          │          │
    └──────────┴──────────┴──────────┘
                   │
                   ▼
            ┌────────────┐
            │ Message    │
            │ Queue      │
            └────────────┘
```

### Container Architecture (Docker)

```dockerfile
# Example Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY publish/ .
EXPOSE 80
ENTRYPOINT ["dotnet", "AttendanceAdjustmentPOC.dll"]
```

## Monitoring & Logging

### Application Insights

```
Application
    │
    ├──► Performance Metrics
    │      ├─ API Response Times
    │      ├─ Database Query Times
    │      └─ External Service Calls
    │
    ├──► Exception Tracking
    │      ├─ Error Rates
    │      ├─ Stack Traces
    │      └─ User Impact
    │
    └──► Custom Events
           ├─ Adjustment Created
           ├─ Adjustment Approved
           ├─ Adjustment Rejected
           └─ Missing Punches Detected
```

### Health Checks

```csharp
// Health check endpoints
GET /health
GET /health/ready
GET /health/live

// Response
{
  "status": "Healthy",
  "checks": {
    "database": "Healthy",
    "cache": "Healthy",
    "external_services": "Healthy"
  }
}
```

## Performance Considerations

### Query Optimization
- Use indexed columns for filtering
- Implement pagination for large result sets
- Cache frequently accessed data
- Use projection to select only needed fields

### Async Operations
- All I/O operations are async
- Non-blocking database calls
- Parallel processing where possible
- Background job processing for heavy tasks

### Batch Processing
```csharp
// Process multiple adjustments in batch
public async Task<List<AttendanceAdjustment>>
    ApproveMultipleAdjustmentsAsync(List<int> adjustmentIds, int managerId)
{
    // Batch database operations
    // Use transactions
    // Parallel notification sending
}
```

## Security Considerations

### Data Protection
- Encrypt sensitive data at rest
- Use HTTPS for all communications
- Implement rate limiting
- Input validation and sanitization

### Audit Requirements
- Log all data modifications
- Track user actions
- Maintain immutable audit trail
- Compliance with regulations (GDPR, SOX)

## Future Enhancements

### Planned Architecture Improvements

1. **Event Sourcing**
   - Store all state changes as events
   - Rebuild state from event history
   - Better audit trail

2. **CQRS (Command Query Responsibility Segregation)**
   - Separate read and write models
   - Optimized queries
   - Better scalability

3. **Microservices**
   - Independent deployment
   - Technology flexibility
   - Better fault isolation

4. **Real-time Updates**
   - SignalR for push notifications
   - Live dashboard updates
   - Collaborative features
