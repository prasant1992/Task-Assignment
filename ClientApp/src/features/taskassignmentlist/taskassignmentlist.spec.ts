import { ComponentFixture, TestBed } from '@angular/core/testing';
import { formatDate } from '@angular/common';
import { provideRouter } from '@angular/router';

import { TaskAssignmentService } from '../../core/services/taskassignment-service';
import { ToastService } from '../../core/services/toast-service';
import { TaskAssignmentList } from './taskassignmentlist';
import { TaskItem } from '../../core/services/model/TaskItem';

describe('TaskAssignmentList', () => {
  let component: TaskAssignmentList;
  let fixture: ComponentFixture<TaskAssignmentList>;

  const taskItems: TaskItem[] = [
    {
      id: 1,
      title: 'Task 1',
      description: 'Task description',
      isCompleted: false,
      createdAt: '2026-06-01T09:30:00Z',
      updatedAt: '2026-06-02T14:45:00Z'
    }
  ];

  const taskAssignmentServiceStub = {
    getAll: async () => taskItems,
    delete: async () => true
  };

  const toastServiceStub = {
    info: () => undefined,
    error: () => undefined
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TaskAssignmentList],
      providers: [
        provideRouter([]),
        { provide: TaskAssignmentService, useValue: taskAssignmentServiceStub },
        { provide: ToastService, useValue: toastServiceStub }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TaskAssignmentList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render created and updated timestamps for each task', async () => {
    await fixture.whenStable();
    fixture.detectChanges();

    const textContent = fixture.nativeElement.textContent;
    const expectedCreatedAt = formatDate(taskItems[0].createdAt, 'medium', 'en-US');
    const expectedUpdatedAt = formatDate(taskItems[0].updatedAt!, 'medium', 'en-US');

    expect(textContent).toContain('Created:');
    expect(textContent).toContain('Updated:');
    expect(textContent).toContain(expectedCreatedAt);
    expect(textContent).toContain(expectedUpdatedAt);
  });
});
