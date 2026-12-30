<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::table('research_projects', function (Blueprint $table) {
            $table->string('unity_token_hash', 64)->nullable();
            $table->timestamp('unity_token_expires_at')->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('research_projects', function (Blueprint $table) {
            $table->dropColumn(['unity_token_hash', 'unity_token_expires_at']);
        });
    }
};
