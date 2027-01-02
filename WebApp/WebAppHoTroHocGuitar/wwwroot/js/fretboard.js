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

    // JavaScript của các Selector để chọn các nốt nhạc trên cần đàn
    const scaleFormulas = {
        major: [0, 2, 4, 5, 7, 9, 11],
        minor: [0, 2, 3, 5, 7, 8, 10],
        pentatonicMajor: [0, 2, 4, 7, 9],
        pentatonicMinor: [0, 3, 5, 7, 10],
        blues: [0, 3, 5, 6, 7, 10],
        harmonicMinor: [0, 2, 3, 5, 7, 8, 11],
        dorian: [0, 2, 3, 5, 7, 9, 10],
        phrygian: [0, 1, 3, 5, 7, 8, 10],
        lydian: [0, 2, 4, 6, 7, 9, 11],
        mixolydian: [0, 2, 4, 5, 7, 9, 10]
    };

    const rootSelect = document.getElementById("root-select");
    const scaleGroup = document.getElementById("scale-group");
    const scaleSelect = document.getElementById("scale-select");

    function updateScaleHighlight() {
        const allNodes = nodesGroup.querySelectorAll(".fret-node");
        const selectedRoot = rootSelect ? rootSelect.value : "";
        
        const selectedScale = scaleSelect ? scaleSelect.value : "major";

        allNodes.forEach(node => {
            node.classList.remove("is-root", "is-scale");
        });

        if (!selectedRoot) return;

        const rootIndex = notes.indexOf(selectedRoot);
        const intervals = scaleFormulas[selectedScale] || scaleFormulas.major;
        const scaleNotes = new Set(
            intervals.map(step => notes[(rootIndex + step) % 12])
        );

        allNodes.forEach(node => {
            const note = node.dataset.note;
            if (note === selectedRoot) {
                node.classList.add("is-root");
            } else if (scaleNotes.has(note)) {
                node.classList.add("is-scale");
            }
        });
    }

    function syncScaleVisibility() {
        if (!rootSelect || !scaleGroup || !scaleSelect) return;

        if (rootSelect.value) {
            scaleGroup.classList.remove("is-hidden");
            scaleSelect.value = "major"; 
        } else {
            scaleGroup.classList.add("is-hidden");
        }

        updateScaleHighlight();
    }

    if (rootSelect) {
        rootSelect.addEventListener("change", syncScaleVisibility);
    }

    if (scaleSelect) {
        scaleSelect.addEventListener("change", updateScaleHighlight);
    }
    // Code đổi ngôn ngữ
    function refreshFretboardLanguage(lang = window.appLang || "en") {
        nodesGroup.querySelectorAll(".fret-node").forEach(node => {
            const label = node.querySelector(".fret-label");
            if (label && node.dataset.note && typeof window.formatNoteName === "function") {
                label.textContent = window.formatNoteName(node.dataset.note, lang);
            }
        });

        if (rootSelect) {
            const dict = (typeof window.UI_TEXT !== "undefined" && (window.UI_TEXT[lang] || window.UI_TEXT.en)) || null;
            Array.from(rootSelect.options).forEach(opt => {
                if (!opt.value) {
                    if (dict && dict["fb.noneHover"]) {
                        opt.textContent = dict["fb.noneHover"];
                    }
                } else if (typeof window.formatNoteName === "function") {
                    opt.textContent = window.formatNoteName(opt.value, lang);
                }
            });
        }
    }

    refreshFretboardLanguage(window.appLang || "en");

    window.addEventListener("languageChanged", (e) => {
        refreshFretboardLanguage(e.detail?.lang || window.appLang);
    });
})();