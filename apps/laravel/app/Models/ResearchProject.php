<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class ResearchProject extends Model
{
    public $incrementing = false;
    protected $keyType = 'string';
    protected $fillable = ['id', 'user_id', 'revision', 'document'];
    protected $hidden = ['unity_token_hash', 'unity_token_expires_at'];

    protected function casts(): array
    {
        return ['document' => 'array', 'unity_token_expires_at' => 'datetime'];
    }

    public function reviewers(): BelongsToMany
    {
        return $this->belongsToMany(User::class, 'research_project_reviewers');
    }

    public function workspaceDocument(): array
    {
        return [...$this->document, 'id' => $this->id, 'ownerId' => (string) $this->user_id, 'revision' => $this->revision];
    }

    public function files(): HasMany
    {
        return $this->hasMany(ResearchProjectFile::class);
    }

    public function reviews(): HasMany
    {
        return $this->hasMany(ResearchReview::class);
    }

    public function owner(): BelongsTo
    {
        return $this->belongsTo(User::class, 'user_id');
    }
}
