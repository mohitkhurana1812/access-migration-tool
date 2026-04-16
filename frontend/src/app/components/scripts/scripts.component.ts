import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AnalysisService, SqlScripts } from '../../services/analysis.service';

@Component({
  selector: 'app-scripts',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTabsModule,
    MatSnackBarModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './scripts.component.html',
  styleUrls: ['./scripts.component.scss']
})
export class ScriptsComponent implements OnInit {
  fileId: string = '';
  tableName: string = 'MigratedTable';
  isLoading = true;
  scripts: SqlScripts | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private analysisService: AnalysisService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.fileId = this.route.snapshot.paramMap.get('fileId') || '';
    this.tableName = this.route.snapshot.queryParamMap.get('tableName')
      || 'MigratedTable';

    if (this.fileId) {
      this.loadScripts();
    }
  }

  loadScripts() {
    this.isLoading = true;
    this.analysisService.getScripts(this.fileId, this.tableName).subscribe({
      next: (scripts) => {
        this.scripts = scripts;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.snackBar.open(
          err.error?.error || 'Failed to load scripts',
          'Close',
          { duration: 4000 }
        );
      }
    });
  }

  copyToClipboard(text: string, label: string) {
    navigator.clipboard.writeText(text).then(() => {
      this.snackBar.open(`${label} copied to clipboard`, 'Close', {
        duration: 2000
      });
    });
  }

  downloadScript(content: string, filename: string) {
    const blob = new Blob([content], { type: 'text/plain' });
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    window.URL.revokeObjectURL(url);
  }

  downloadAllScripts() {
    if (!this.scripts) return;
    const combined = `${this.scripts.createTableScript}\n\n${this.scripts.insertScript}`;
    this.downloadScript(combined, `${this.tableName}-migration.sql`);
  }

  goBack() {
    this.router.navigate(['/analysis', this.fileId]);
  }

  goHome() {
    this.router.navigate(['/upload']);
  }
}