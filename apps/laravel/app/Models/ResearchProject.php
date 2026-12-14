<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class ResearchProject extends Model
{
    public $incrementing = false;
    protected $keyType = 'string';

    protected function casts(): array
    {
        return ['document' => 'array'];
    }

    public function workspaceDocument(): array
    {
        return [...$this->document, 'id' => $this->id, 'ownerId' => (string) $this->user_id, 'revision' => $this->revision];
    }
}