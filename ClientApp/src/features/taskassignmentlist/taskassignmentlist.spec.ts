import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { TaskAssignmentService } from '../../core/services/taskassignment-service';
import { ToastService } from '../../core/services/toast-service';
import { TaskAssignmentList } from './taskassignmentlist';

describe('TaskAssignmentList', () => {
  let component: TaskAssignmentList;
  let fixture: ComponentFixture<TaskAssignmentList>;

  const taskAssignmentServiceStub = {
    getAll: async () => [],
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
});
