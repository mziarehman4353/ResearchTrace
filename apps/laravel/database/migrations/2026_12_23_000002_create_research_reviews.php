<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('research_reviews', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->foreignUuid('research_project_id')->constrained()->cascadeOnDelete();
            $table->foreignId('reviewer_id')->constrained('users')->cascadeOnDelete();
            $table->unsignedInteger('submitted_revision');
            $table->json('snapshot');
            $table->json('file_manifest');
            $table->string('status', 24)->default('pending');
            $table->string('pending_key', 80)->nullable()->unique();
            $table->text('request_note')->nullable();
            $table->date('due_date')->nullable();
            $table->json('ratings')->nullable();
            $table->text('feedback')->nullable();
            $table->timestamp('resolved_at')->nullable();
            $table->timestamps();
            $table->index(['reviewer_id', 'status']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('research_reviews');
    }
};
