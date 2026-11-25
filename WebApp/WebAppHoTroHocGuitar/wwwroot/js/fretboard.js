(() => {
    const svgNS = "http://www.w3.org/2000/svg";
    const nodesGroup = document.getElementById("fret-nodes");
    if (!nodesGroup) return;

    const notes = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"];
    // Top string (y=40, thin) to Bottom string (y=200, thick)
    const openStringNotes = ["E", "B", "G", "D", "A", "E"];
    // Standard tuning MIDI numbers: E4, B3, G3, D3, A2, E2
    const openMidiNotes = [64, 59, 55, 50, 45, 40];
    const stringYs = [40, 72, 104, 136, 168, 200];

    const fretCount = 18;
    const firstColumnX = 87;
    const fretStepX = 90;

    let audioCtx = null;

    function getAudioContext() {
        const AudioContextClass = window.AudioContext || window.webkitAudioContext;
        if (!AudioContextClass) return null;

        if (!audioCtx) {
            audioCtx = new AudioContextClass();
        }
        if (audioCtx.state === "suspended") {
            audioCtx.resume();
        }
        return audioCtx;
    }

    function playPluck(midiNote) {
    const ctx = getAudioContext();
    if (!ctx) return;

    const freq = 440 * Math.pow(2, (midiNote - 69) / 12);
    const now = ctx.currentTime;

    // Normalize pitch position from 0.0 (MIDI 40 / E2) to 1.0 (MIDI 82 / A#5)
    const t = Math.min(1, Math.max(0, (midiNote - 40) / 42));

    // Perceived loudness curve: strong on low notes (0.55), tamed on high notes (0.14)
    const peakGain = 0.55 * Math.pow(1 - t, 1.4) + 0.14;

    const oscMain = ctx.createOscillator();
    const oscOvertone = ctx.createOscillator();
    const overtoneGain = ctx.createGain();
    const lowShelf = ctx.createBiquadFilter();
    const filter = ctx.createBiquadFilter();
    const gain = ctx.createGain();

    // Main string fundamental
    oscMain.type = "triangle";
    oscMain.frequency.setValueAtTime(freq, now);

    // Subtle 2nd harmonic (octave above) — strong on bass strings, fades out on high notes
    oscOvertone.type = "triangle";
    oscOvertone.frequency.setValueAtTime(freq * 2, now);
    overtoneGain.gain.setValueAtTime(0.32 * (1 - t), now);

    // Warm body boost for lower notes
    lowShelf.type = "lowshelf";
    lowShelf.frequency.setValueAtTime(220, now);
    lowShelf.gain.setValueAtTime(6 * (1 - t), now);

    // Pluck brightness envelope
    filter.type = "lowpass";
    filter.frequency.setValueAtTime(Math.min(freq * 6, 4200), now);
    filter.frequency.exponentialRampToValueAtTime(Math.max(freq * 2.2, 280), now + 1.0);

    // Volume envelope
    gain.gain.setValueAtTime(0.001, now);
    gain.gain.exponentialRampToValueAtTime(peakGain, now + 0.012);
    gain.gain.exponentialRampToValueAtTime(0.0008, now + 1.45);

    // Signal routing
    oscMain.connect(lowShelf);
    oscOvertone.connect(overtoneGain);
    overtoneGain.connect(lowShelf);

    lowShelf.connect(filter);
    filter.connect(gain);
    gain.connect(ctx.destination);

    oscMain.start(now);
    oscOvertone.start(now);
    oscMain.stop(now + 1.5);
    oscOvertone.stop(now + 1.5);
}

    for (let s = 0; s < stringYs.length; s++) {
        const openIndex = notes.indexOf(openStringNotes[s]);
        const openMidi = openMidiNotes[s];

        for (let f = 0; f <= fretCount; f++) {
            const cx = firstColumnX + f * fretStepX;
            const cy = stringYs[s];
            const noteName = notes[(openIndex + f) % 12];
            const midiNote = openMidi + f;

            const nodeGroup = document.createElementNS(svgNS, "g");
            nodeGroup.classList.add("fret-node");
            nodeGroup.dataset.string = s;
            nodeGroup.dataset.fret = f;
            nodeGroup.dataset.note = noteName;
            nodeGroup.dataset.midi = midiNote;

            const circle = document.createElementNS(svgNS, "circle");
            circle.setAttribute("cx", cx);
            circle.setAttribute("cy", cy);
            circle.setAttribute("r", "14");
            circle.classList.add("fret-circle");

            const text = document.createElementNS(svgNS, "text");
            text.setAttribute("x", cx);
            text.setAttribute("y", cy);
            text.classList.add("fret-label");
            text.textContent = noteName;

            nodeGroup.appendChild(circle);
            nodeGroup.appendChild(text);

            nodeGroup.addEventListener("click", () => {
                playPluck(midiNote);
            });

            nodesGroup.appendChild(nodeGroup);
        }
    }
})();