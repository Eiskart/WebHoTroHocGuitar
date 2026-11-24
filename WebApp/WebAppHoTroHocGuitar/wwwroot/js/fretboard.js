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

    // Slightly higher peak gain for lower notes (below MIDI 52 / E3)
    const lowBoost = midiNote < 52 ? Math.min(1.6, 1 + (52 - midiNote) * 0.03) : 1;
    const peakGain = Math.min(0.45, 0.25 * lowBoost);

    const osc = ctx.createOscillator();
    const filter = ctx.createBiquadFilter();
    const gain = ctx.createGain();

    osc.type = "triangle";
    osc.frequency.setValueAtTime(freq, now);

    filter.type = "lowpass";
    filter.frequency.setValueAtTime(Math.min(freq * 6, 4200), now);
    filter.frequency.exponentialRampToValueAtTime(Math.max(freq * 2.2, 260), now + 1.0);

    gain.gain.setValueAtTime(0.001, now);
    gain.gain.exponentialRampToValueAtTime(peakGain, now + 0.012);
    gain.gain.exponentialRampToValueAtTime(0.0008, now + 1.45);

    osc.connect(filter);
    filter.connect(gain);
    gain.connect(ctx.destination);

    osc.start(now);
    osc.stop(now + 1.5);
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