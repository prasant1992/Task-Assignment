import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TaskAssignmentService } from '../../core/services/taskassignment-service';
import { TaskItem } from '../../core/services/model/TaskItem';
import { ToastService } from '../../core/services/toast-service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-create',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './create.html',
  styleUrl: './create.css'
})
export class Create implements OnInit {
  protected taskForm: FormGroup = new FormGroup({});
  protected taskAssignmentService = inject(TaskAssignmentService);
  protected toastService = inject(ToastService);
  protected router = inject(Router);

  ngOnInit(): void {
    this.initialiseForm();
  }

  initialiseForm() {
    this.taskForm = new FormGroup({
      title: new FormControl('', Validators.required),
      description: new FormControl('', Validators.required),
      isCompleted: new FormControl(false)
    });
  }

  onSubmit() {
    const item: TaskItem = {
      id: 0,
      title: this.taskForm.value.title,
      description: this.taskForm.value.description,
      isCompleted: this.taskForm.value.isCompleted,
      createdAt: new Date().toISOString()
    };

    this.taskAssignmentService.create(item).subscribe({
      next: () => {
        this.toastService.info('Item saved successfully');
        this.router.navigateByUrl('/');
      },
      error: () => this.toastService.error('Unable to save entry')
    });
  }
}
