for (const trigger of document.querySelectorAll("[data-panel]")) {
    const panel = document.getElementById(trigger.dataset.panel);
    if (!panel || typeof panel.showModal !== "function") continue;

    const video = panel.querySelector("video[data-film]");
    trigger.setAttribute("aria-haspopup", "dialog");
    trigger.setAttribute("aria-controls", panel.id);
    trigger.addEventListener("click", (event) => {
        if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        event.preventDefault();
        if (video && !video.hasAttribute("src")) video.src = video.dataset.film;
        panel.showModal();
    });
    panel.addEventListener("close", () => {
        video?.pause();
        trigger.focus();
    });
}

const walkthrough = document.querySelector("[data-walkthrough]");
if (walkthrough) {
    const video = walkthrough.querySelector("[data-walkthrough-video]");
    const chapters = [...walkthrough.querySelectorAll("[data-seek]")];
    const active = walkthrough.querySelector("[data-walkthrough-active]");
    function updateChapter() {
        const current = chapters.findLast(chapter => Number(chapter.dataset.seek) <= video.currentTime) ?? chapters[0];
        for (const chapter of chapters) {
            if (chapter === current) chapter.setAttribute("aria-current", "true");
            else chapter.removeAttribute("aria-current");
        }
        active.textContent = current.querySelector("span").textContent;
    }
    for (const chapter of chapters) chapter.addEventListener("click", () => {
        video.currentTime = Number(chapter.dataset.seek);
        video.play().catch(() => {});
        updateChapter();
    });
    video.addEventListener("timeupdate", updateChapter);
    video.addEventListener("seeked", updateChapter);
    const requested = new URLSearchParams(location.search).get("chapter");
    if (requested !== null && /^\d+$/.test(requested) && chapters[Number(requested)]) {
        const seekRequested = () => { video.currentTime = Number(chapters[Number(requested)].dataset.seek); updateChapter(); };
        if (video.readyState > 0) seekRequested();
        else video.addEventListener("loadedmetadata", seekRequested, { once: true });
    }
}
