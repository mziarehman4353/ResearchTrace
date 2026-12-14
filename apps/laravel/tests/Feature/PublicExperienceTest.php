<?php

namespace Tests\Feature;

use App\Models\User;
use Illuminate\Auth\Notifications\ResetPassword;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Facades\Notification;
use Tests\TestCase;

class PublicExperienceTest extends TestCase
{
    use RefreshDatabase;

    public function test_registration_always_creates_an_individual_researcher(): void
    {
        $this->get('/register')->assertOk();
        $this->post('/register', [
            'name' => 'New researcher', 'email' => 'RESEARCH@example.test',
            'password' => 'Research-password-one', 'password_confirmation' => 'Research-password-one',
            'role' => 'admin',
        ])->assertRedirect('/workspace');
        $user = User::query()->where('email', 'research@example.test')->firstOrFail();
        $this->assertAuthenticatedAs($user);
        $this->assertSame(User::RESEARCHER, $user->role);
        $this->assertTrue(Hash::check('Research-password-one', $user->password));
        $this->get('/admin/researchers')->assertForbidden();
        $this->post('/sign-out');
        $this->post('/sign-in', ['email' => $user->email, 'password' => 'Research-password-one'])->assertRedirect('/dashboard');
    }

    public function test_password_recovery_uses_a_single_use_token_and_generic_response(): void
    {
        Notification::fake();
        $user = User::factory()->create();
        $this->post('/forgot-password', ['email' => 'missing@example.test'])->assertSessionHas('status');
        Notification::assertNothingSent();
        $this->post('/forgot-password', ['email' => strtoupper($user->email)])->assertSessionHas('status');
        $email = Notification::sent($user, ResetPassword::class)->sole();
        $this->get('/reset-password/'.$email->token.'?email='.urlencode($user->email))->assertOk()->assertSee('Reset password');
        $reset = ['email' => $user->email, 'token' => $email->token, 'password' => 'New-research-password', 'password_confirmation' => 'New-research-password'];
        $this->post('/reset-password', $reset)->assertRedirect('/sign-in');
        $this->assertTrue(Hash::check($reset['password'], $user->fresh()->password));
        $this->post('/reset-password', $reset)->assertSessionHasErrors('email');
        $this->post('/sign-in', ['email' => $user->email, 'password' => $reset['password']])->assertRedirect('/dashboard');
    }

    public function test_both_public_experiences_use_the_unity_presentation(): void
    {
        $this->get('/lab')->assertOk()->assertSee('RT-EXP-001')->assertSee('Experiment bench');
        $this->get('/animation?station=experiment')->assertOk()->assertSee('RT-EXP-001')->assertSee('Playback position');
    }
}