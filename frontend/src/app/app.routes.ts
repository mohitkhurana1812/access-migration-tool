import { Routes } from '@angular/router';
import { UploadComponent } from './components/upload/upload.component';
import { AnalysisComponent } from './components/analysis/analysis.component';
import { ScriptsComponent } from './components/scripts/scripts.component';

export const routes: Routes = [
  { path: '', redirectTo: 'upload', pathMatch: 'full' },
  { path: 'upload', component: UploadComponent },
  { path: 'analysis/:fileId', component: AnalysisComponent },
  { path: 'scripts/:fileId', component: ScriptsComponent },
  { path: '**', redirectTo: 'upload' }
];