const tour = document.querySelector("[data-tour]");
const captions = JSON.parse(tour.querySelector("[data-captions]").textContent);
const caption = tour.querySelector("[data-caption]");
const buttons = [...tour.querySelectorAll("[data-station]")];
const playback = tour.querySelector("[data-play]");
const motion = matchMedia("(prefers-reduced-motion: reduce)");
let current = 0;
let timer;

function select(index) {
  current = index;
  tour.dataset.active = String(index);
  caption.textContent = captions[index];
  buttons.forEach((button, position) => button.setAttribute("aria-pressed", String(position === index)));
}

function play(enabled) {
  clearInterval(timer);
  timer = enabled ? setInterval(() => select((current + 1) % buttons.length), 3500) : undefined;
  playback.setAttribute("aria-label", enabled ? "Pause tour" : "Play tour");
  playback.firstElementChild.textContent = enabled ? "Ⅱ" : "▶";
}

for (const button of buttons) button.addEventListener("click", () => {
  play(false);
  select(Number(button.dataset.station));
});
playback.addEventListener("click", () => play(timer === undefined));
motion.addEventListener("change", event => { if (event.matches) play(false); });
select(0);
play(!motion.matches);