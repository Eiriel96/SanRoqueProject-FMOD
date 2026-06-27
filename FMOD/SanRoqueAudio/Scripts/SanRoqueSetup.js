function sanRoqueEnsureBank(name) {
    var bank = studio.project.lookup("bank:/" + name);
    if (!bank) {
        bank = studio.project.create("Bank");
        bank.name = name;
        bank.folder = studio.project.workspace.masterBankFolder;
    }
    return bank;
}

function sanRoqueEnsureEventFolder(name) {
    var folder = studio.project.lookup("event:/" + name);
    if (!folder) {
        folder = studio.project.create("EventFolder");
        folder.name = name;
        folder.folder = studio.project.workspace.masterEventFolder;
    }
    return folder;
}

function sanRoqueEnsureEvent(path, bank) {
    var event = studio.project.lookup(path);
    if (event) {
        if (bank && event.relationships.banks.destinations.indexOf(bank) < 0) {
            event.relationships.banks.add(bank);
        }
        return event;
    }

    var parts = path.replace("event:/", "").split("/");
    var eventName = parts.pop();
    var folder = parts.length > 0
        ? sanRoqueEnsureEventFolder(parts[0])
        : studio.project.workspace.masterEventFolder;

    event = studio.project.create("Event");
    event.name = eventName;
    event.folder = folder;

    if (bank) {
        event.relationships.banks.add(bank);
    }

    return event;
}

function sanRoqueAudioAsset(fileName) {
    var asset = studio.project.workspace.masterAssetFolder.getAsset(fileName);
    if (asset) {
        return asset;
    }

    var projectRoot = studio.project.filePath.replace(/\\/g, "/").replace(/\/[^\/]+\.fspro$/, "");
    return studio.project.importAudioFile(projectRoot + "/AudioAssets/" + fileName);
}

function sanRoqueEnsureSound(event, fileName, length) {
    var existingSounds = studio.project.model.SingleSound.findInstances({ searchContext: event });
    if (existingSounds && existingSounds.length > 0) {
        return;
    }

    var audio = sanRoqueAudioAsset(fileName);
    if (!audio) return;

    var sound = event.masterTrack.addSound(event.timeline, "SingleSound", 0, length);
    sound.audioFile = audio;
}

function sanRoqueEnsureMultiSound(event, fileNames, length) {
    var existingMultiSounds = studio.project.model.MultiSound.findInstances({ searchContext: event });
    if (existingMultiSounds && existingMultiSounds.length > 0) {
        return;
    }

    var multiSound = event.masterTrack.addSound(event.timeline, "MultiSound", 0, length);

    for (var i = 0; i < fileNames.length; i++) {
        var audio = sanRoqueAudioAsset(fileNames[i]);
        if (!audio) continue;

        var childSound = studio.project.create("SingleSound");
        childSound.audioFile = audio;
        childSound.owner = multiSound;
    }
}

function sanRoqueSetupFmodProject() {
    var uiBank = sanRoqueEnsureBank("UI");
    var sfxBank = sanRoqueEnsureBank("SFX");
    var ambienceBank = sanRoqueEnsureBank("Ambience");
    var musicBank = sanRoqueEnsureBank("Music");

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Menu/Main", uiBank),
        ["sanroque_menu_main_a.wav", "sanroque_menu_main_b.wav", "sanroque_menu_main_c.wav"],
        3.2);

    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Menu/Intro", uiBank), "sanroque_menu_intro.wav", 1.8);

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Menu/Options", uiBank),
        ["sanroque_menu_options_a.wav", "sanroque_menu_options_b.wav"],
        3.2);

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Menu/ExitHover", uiBank),
        ["sanroque_menu_exit_a.wav", "sanroque_menu_exit_b.wav"],
        1.6);

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Ambience/ShelterLow", ambienceBank),
        ["sanroque_ambience_low_a.wav", "sanroque_ambience_low_b.wav"],
        4.8);

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Ambience/ShelterHigh", ambienceBank),
        ["sanroque_ambience_high_a.wav", "sanroque_ambience_high_b.wav"],
        4.8);

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Music/Explore", musicBank),
        ["sanroque_music_explore_a.wav", "sanroque_music_explore_b.wav"],
        5.8);

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Music/Pause", musicBank),
        ["sanroque_music_pause_a.wav", "sanroque_music_pause_b.wav"],
        5.8);

    sanRoqueEnsureMultiSound(
        sanRoqueEnsureEvent("event:/Music/Tension", musicBank),
        ["sanroque_music_tension_a.wav", "sanroque_music_tension_b.wav"],
        5.8);

    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/Purchase", uiBank), "sanroque_ui.wav", 0.18);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/CannotAfford", uiBank), "sanroque_ui.wav", 0.18);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/EndOfDay", uiBank), "sanroque_ui.wav", 0.18);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/GameOver", uiBank), "sanroque_gameover.wav", 0.45);

    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/PurchaseSuccess", uiBank), "sanroque_purchase_success.wav", 0.35);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/PurchaseDenied", uiBank), "sanroque_purchase_denied.wav", 0.45);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/StartOfDayStinger", uiBank), "sanroque_start_day.wav", 0.75);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/EndOfDayStinger", uiBank), "sanroque_end_day.wav", 0.8);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/UI/GameOverStinger", uiBank), "sanroque_gameover_stinger.wav", 1.05);

    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Shelter/UnlockPen", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Shelter/UnlockPenStinger", sfxBank), "sanroque_pen_unlock.wav", 0.55);

    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Bark", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Happy", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Sad", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Angry", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Eat", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Drink", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Petting", sfxBank), "sanroque_sfx.wav", 0.22);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/Medicine", sfxBank), "sanroque_sfx.wav", 0.22);

    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/BarkAction", sfxBank), "sanroque_animal_bark.wav", 0.26);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/HappyAction", sfxBank), "sanroque_animal_happy.wav", 0.36);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/SadAction", sfxBank), "sanroque_animal_sad.wav", 0.5);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/AngryAction", sfxBank), "sanroque_animal_angry.wav", 0.36);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/EatAction", sfxBank), "sanroque_animal_eat.wav", 0.32);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/DrinkAction", sfxBank), "sanroque_animal_drink.wav", 0.34);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/PettingAction", sfxBank), "sanroque_animal_petting.wav", 0.38);
    sanRoqueEnsureSound(sanRoqueEnsureEvent("event:/Animals/MedicineAction", sfxBank), "sanroque_animal_medicine.wav", 0.42);

    studio.project.save();
}

studio.menu.addMenuItem({
    name: "San Roque\\Crear Banks y Events",
    execute: sanRoqueSetupFmodProject
});
