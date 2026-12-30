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

    public function test_local_reset_is_only_retrievable_from_the_console_until_used(): void
    {
        config(['app.env' => 'local']);
        config(['mail.default' => 'log']);
        $user = User::factory()->create();
        $this->get('/forgot-password')->assertOk()->assertSee('Local mode');
        $this->post('/forgot-password', ['email' => $user->email])->assertSessionHas('status');
        $this->get('/forgot-password')->assertDontSee('/reset-password/');
        $url = trim(\Illuminate\Support\Facades\Crypt::decryptString(cache('local-reset:'.$user->id)));
        $this->artisan('researchtrace:reset-link', ['email' => $user->email])->expectsOutput($url)->assertSuccessful();
        $this->get($url)->assertOk()->assertSee($user->email);
        $this->post('/reset-password', [
            'email' => $user->email, 'token' => basename(parse_url($url, PHP_URL_PATH)),
            'password' => 'Updated-local-password', 'password_confirmation' => 'Updated-local-password',
        ])->assertRedirect('/sign-in');
        $this->artisan('researchtrace:reset-link', ['email' => $user->email])->assertFailed();
    }

    public function test_password_recovery_uses_a_single_use_token_and_generic_response(): void
    {
        config(['mail.default' => 'smtp']);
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
        $this->get('/')->assertOk()
            ->assertSee('Browse research')
            ->assertSee(route('research.examples'), false)
            ->assertSee('Start a study')
            ->assertSee(route('register'), false)
            ->assertSee('Explore the virtual lab')
            ->assertSee('Guided studies')
            ->assertDontSee('Framework-Based Web Programming')
            ->assertDontSee('Virtual World')
            ->assertDontSee('Computer Animation')
            ->assertDontSee('Academic student project')
            ->assertDontSee('Laravel')
            ->assertDontSee('Unity')
            ->assertDontSee('Blender');
        $this->get('/lab')->assertOk()->assertSee('RT-JKT-001')->assertSee('Jakarta Air Quality Dataset');
        $this->get('/animation?station=experiment')->assertOk()->assertSee('RT-JKT-001')->assertSee('Playback position');
    }

    public function test_public_sample_stays_selected_between_lab_animation_and_exhibit_data(): void
    {
        $samples = app(\App\Support\FkiProjects::class)->all();
        foreach ($samples as $sample) {
            $id = $sample['id'];
            $this->get('/lab?study='.$id)->assertOk()->assertSee($sample['trace']['title'])->assertSee('data-room-image="0"', false)
                ->assertSee(route('animation', ['study' => $id]), false)->assertDontSee('Illustrative monthly PM2.5');
            $this->get('/animation?study='.$id.'&station=experiment')->assertOk()->assertSee($sample['trace']['result'])
                ->assertSee(route('lab', ['study' => $id]), false)->assertDontSee('class="bars"', false);
            $this->getJson('/api/v1/exhibits/samples/'.$id)->assertOk()->assertJsonPath('projectId', $id);
        }
        $this->get('/lab?study=unknown')->assertNotFound();
        $this->get('/animation?study[]=RT-FKI-001')->assertNotFound();
    }

    public function test_presentation_film_supports_browser_byte_ranges(): void
    {
        $film = tempnam(sys_get_temp_dir(), 'researchtrace-film-');
        file_put_contents($film, 'sample video bytes');
        try {
            $this->partialMock(\App\Support\Presentation::class)
                ->shouldReceive('artifact')->with('film')->andReturn($film);

            $this->get('/presentation/film', ['Range' => 'bytes=0-5'])
                ->assertStatus(206)
                ->assertHeader('Content-Type', 'video/mp4')
                ->assertHeader('Content-Range', 'bytes 0-5/18');
            $this->get('/presentation/arbitrary')->assertNotFound();
        } finally {
            unlink($film);
        }
    }

    public function test_walkthrough_is_embedded_on_homepage_and_has_chapter_navigation(): void
    {
        $manifest = tempnam(sys_get_temp_dir(), 'researchtrace-chapters-');
        $video = tempnam(sys_get_temp_dir(), 'researchtrace-walkthrough-');
        $captions = tempnam(sys_get_temp_dir(), 'researchtrace-vtt-');
        file_put_contents($manifest, json_encode(['chapters' => [
            ['title' => 'Campus arrival', 'caption' => 'Welcome to the research campus.', 'start' => 0, 'end' => 15],
            ['title' => 'Research Workspace', 'caption' => 'Develop a research question.', 'start' => 15, 'end' => 30],
        ]], JSON_THROW_ON_ERROR));
        file_put_contents($video, 'walkthrough video sample');
        file_put_contents($captions, "WEBVTT\n\n00:00:00.000 --> 00:00:15.000\nWelcome\n");
        try {
            $this->partialMock(\App\Support\Presentation::class)->shouldReceive('artifact')->andReturnUsing(fn ($asset) => match ($asset) {
                'walkthrough' => $video, 'walkthrough-chapters' => $manifest, 'walkthrough-captions' => $captions, default => null,
            });
            $this->get('/')->assertOk()->assertSee('Inside the ResearchTrace Institute')->assertSee('Explore chapters');
            $this->get('/walkthrough')->assertOk()->assertSee('Campus arrival')->assertSee('data-seek="15"', false)->assertSee('Read the full walkthrough transcript');
            $this->get('/lab')->assertOk()->assertSee('Watch institution walkthrough');
            $this->get('/presentation/walkthrough', ['Range' => 'bytes=0-5'])->assertStatus(206)->assertHeader('Content-Type', 'video/mp4');
            $this->get('/presentation/walkthrough-captions')->assertOk()->assertHeader('Content-Type', 'text/vtt; charset=UTF-8');
        } finally {
            unlink($manifest);
            unlink($video);
            unlink($captions);
        }
    }
}
