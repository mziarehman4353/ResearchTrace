<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class ResearchReview extends Model
{
    use HasUuids;

    public const STATUSES = ['pending' => 'Pending review', 'approved' => 'Approved', 'changes_requested' => 'Changes requested', 'withdrawn' => 'Withdrawn'];
    public const CRITERIA = ['question' => 'Research question and scope', 'provenance' => 'Data provenance and documentation', 'method' => 'Methodology and results', 'evidence' => 'Evidence, claims and limitations'];
    public const RATINGS = [1 => 'Major revision needed', 2 => 'Needs improvement', 3 => 'Meets expectations', 4 => 'Strong'];

    protected $fillable = ['research_project_id', 'reviewer_id', 'submitted_revision', 'snapshot', 'file_manifest', 'status', 'pending_key', 'request_note', 'due_date', 'ratings', 'feedback', 'resolved_at'];
    protected $hidden = ['pending_key'];

    protected function casts(): array
    {
        return ['snapshot' => 'array', 'file_manifest' => 'array', 'ratings' => 'array', 'due_date' => 'date', 'resolved_at' => 'datetime'];
    }

    public function project(): BelongsTo
    {
        return $this->belongsTo(ResearchProject::class, 'research_project_id');
    }

    public function reviewer(): BelongsTo
    {
        return $this->belongsTo(User::class, 'reviewer_id');
    }

    public function isPending(): bool
    {
        return $this->status === 'pending';
    }

    public function isOverdue(): bool
    {
        return $this->isPending() && $this->due_date !== null && $this->due_date->isBefore(today());
    }
}
