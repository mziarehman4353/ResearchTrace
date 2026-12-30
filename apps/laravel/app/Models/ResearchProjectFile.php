<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

class ResearchProjectFile extends Model
{
    use HasUuids;

    protected $fillable = ['filename', 'description', 'size', 'sha256', 'contents'];
    protected $hidden = ['contents'];
}
