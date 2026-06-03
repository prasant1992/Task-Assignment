import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';

import { TaskAssignmentService } from '../../core/services/taskassignment-service';
import { ToastService } from '../../core/services/toast-service';
import { Create } from './create';

describe('Create', () => {
  let component: Create;
  let fixture: ComponentFixture<Create>;

  const taskAssignmentServiceStub = {
    create: () => of()
  };

  const toastServiceStub = {
    info: () => undefined,
    error: () => undefined
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Create],
      providers: [
        provideRouter([]),
        { provide: TaskAssignmentService, useValue: taskAssignmentServiceStub },
        { provide: ToastService, useValue: toastServiceStub }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(Create);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
