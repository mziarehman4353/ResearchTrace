<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('research_project_reviewers', function (Blueprint $table) {
            $table->foreignUuid('research_project_id')->constrained()->cascadeOnDelete();
            $table->foreignId('user_id')->constrained()->cascadeOnDelete();
            $table->primary(['research_project_id', 'user_id']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('research_project_reviewers');
    }
};
