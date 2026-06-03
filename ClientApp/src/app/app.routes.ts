import { Routes } from '@angular/router';
import { Create } from '../features/create/create';
import { TaskAssignmentList } from '../features/taskassignmentlist/taskassignmentlist';
import { Edit } from '../features/edit/edit';

export const routes: Routes = [
    { path: '', component: TaskAssignmentList },
    { path: 'create', component: Create },
    { path: 'edit/:id', component: Edit },
    { path: '**', component: TaskAssignmentList }
];
