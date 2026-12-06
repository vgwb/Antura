namespace Antura.Discover
{

    public enum VoiceActorGenre
    {
        Neutral = 0,
        Female = 1,
        Male = 2
    }

    public enum VoiceActors
    {
        Default = 0, // female, neutral, clear diction, mid pitch, minimal emotion
        SILENT = 1, // no spoken words, but can use non-verbal sounds
        NARRATOR = 2, // male, warm, engaging, enthusiastic
        SPECIAL = 3, // fx voice, like a robot or an animal
        ADULT_F = 4, // warm, conversational, adaptable
        ADULT_M = 5, // natural, medium pitch, flexible tone
        SENIOR_F = 6, // warm, gentle rasp, storyteller cadence
        SENIOR_M = 7, // deeper, slower, authoritative but kind
        KID_F = 8, // bright, energetic, quick speech, high pitch
        KID_M = 9 // playful, curious, lively tone, mid-high pitch
    }


    public enum Countries
    {
        International = 0,
        Italy = 1,
        France = 2,
        Poland = 3,
        Spain = 4,
        Germany = 5,
        Portugal = 6,
        Greece = 7,
        UnitedKingdom = 8
    }

    public enum Importance
    {
        Critical = 0, // Absolutely required to reach learning/quest goals
        High = 10, // should appear unless there are strong constraints
        Medium = 20, // Useful but optional; include to enrich or when time allows
        Low = 30, // Nice-to-have filler; use to pace/relieve cognitive load
        Flavor = 40, //  zero impact on goals or gating
        Deprecated = 90 // Legacy content - not used anymore
    }

    public enum AgeRange
    {
        Ages3to5 = 1,       // Preschool
        Ages6to10 = 2,      // Primary school
        Ages11to15 = 3,     // Secondary school
        Ages16Plus = 4      // Adult learning
    }

    public enum Difficulty
    {
        Tutorial = 1,
        Easy = 2,
        Normal = 3,
        Difficult = 4
    }

    public enum CardType
    {
        None = 0,
        Place = 1,        // WHERE - Cities, rivers, mountains, landmarks
        Event = 8,        // WHEN - Historical events, holidays, festivals
        Person = 2,       // WHO - Historical figures, teachers, friends
        Object = 3,       // WHAT - Items to interact with or collect
        Concept = 4,      // THINK - Abstract ideas (friendship, safety, peace)
        Activity = 5,     // DO - Games, puzzles, cooking, sports
        Lore = 6,         // NICE - Optional storytelling/mascot/flavor
        Achievement = 7   // Badges, trophies
    }

    public enum Subject
    {
        None = 0,

        _CORE_SUBJECTS__ = -1,
        Art = 5,              // making and creating
        Culture = 3,          // how people live
        Geography = 2,        // where things are
        History = 1,
        Literature = 8,      // stories and books
        Math = 21,           // numbers and logic
        Science = 4,          // how things work
        Technology = 39,     // applied science

        _KIDS_SPECIFC__ = -2,
        Animal = 40,
        Food = 45,
        Music = 22,
        Plant = 41,
        Recreation = 46,   // leisure & hobbies: dance, crafts, hiking, games
        Space = 42,
        Sport = 32,
        Transportation = 44,   // Cars, planes, boats
        Weather = 43,          // Observable science

        _SOCIAL_PRACTICAL_LIFE__ = -3,
        Civics = 15,        // basic government and citizenship
        Community = 38, // when people organize and help each other locally
        Education = 20,
        Environment = 9,       // caring for nature
        Family = 47,
        Friendship = 48,       // Important social concept
        Health = 10,
        Money = 11,            // basic financial literacy
        Safety = 49,
        Time = 12              // understanding clocks/calendars
    }

    /// <summary>
    /// What the player mainly does in a quest
    /// A quest can have more than one
    /// </summary>
    public enum QuestMechanic
    {
        /// <summary>Reach a specific place: follow a route, find the way, visit landmarks.</summary>
        Navigate = 0,
        /// <summary>Find hidden or scattered objects (seek and find, scavenger hunt).</summary>
        Seek = 1,
        /// <summary>Platforming / movement challenge (jump, avoid, balance).</summary>
        Parkour = 2,
        /// <summary>Escape-room style: solve puzzles, use the right item in the right place.</summary>
        Puzzle = 3,
        /// <summary>Gather clues and infer the answer (investigation).</summary>
        Deduction = 4,
        /// <summary>Legacy: a travel-based quest. Prefer Navigate; kept for old assets.</summary>
        Journey = 5,
        /// <summary>Reflex / score based mini-game play.</summary>
        Arcade = 6,
        /// <summary>Memory based play.</summary>
        Memory = 7,
        /// <summary>Follow the story: dialogues, narration, reading and listening are the main content.</summary>
        Story = 8,
        /// <summary>Gather resources and combine / deliver them to build or fix something.</summary>
        Craft = 9,
        /// <summary>Two players on different devices must talk and share information live to succeed
        /// (e.g. one sees the map, the other the clues). Usually combined with another mechanic.</summary>
        Collaborative = 10
    }

    public enum Status
    {
        Standby = 0, // we don't know yet if it'll go intothe game
        Development = 1, // just started, incomplete
        NeedsReview = 2, // published but someone has to review it
        Production = 3, // in production
        Validated = 10, // by the teachers, after testing
        Archived = -10, // not used anymore
    }

    public enum AssetType
    {
        Image,
        Audio,
        Model3D
    }

    public enum LicenseType
    {
        CC0,        // CC0 - no rights reserved
        CC_BY,      // Attribution required
        CC_BY_SA,   // Attribution + Share Alike
        Licensed,    // Proprietary or custom license
        PublicDomain // Explicitly released into Public Domain
    }

    /// <summary>
    /// Broad competence categories. These are high-level groupings
    /// </summary>
    public enum ActivityCategory
    {
        None = 0,
        Attention = 1,               // Focusing on relevant info and ignoring distractions.
        Coordination = 11,           // Motor precision and timing.
        Emotions = 2,                // Recognizing, managing, and expressing emotions; empathy.
        Flexibility = 3,             // Adapting strategies; switching tasks or rules.
        Knowledge = 14,              // Factual knowledge from various subjects.
        Language = 8,                // Reading, vocabulary, and verbal expression.
        Math = 4,                    // Formal mathematical thinking and problem solving.
        Memory = 5,                  // Holding and recalling information (short or long term).
        Music = 10,                  // Perception and production of sounds, notes, rhythms.
        Numeracy = 13,               // Applying numbers and money in everyday contexts.
        Observation = 12,            // Detecting details, differences, and patterns.
        ProblemSolving = 6,          // Analyzing situations and finding effective solutions.
        ProcessingSpeed = 7,         // Working quickly and accurately under time pressure.
        Sequencing = 9,              // Ordering events or elements logically/chronologically.
    }

    /// <summary>
    /// Specific skills — fine-grained abilities trained or required by an activity.
    /// </summary>
    public enum ActivitySkill
    {
        None = 0,

        // --- Emotional & Social
        Emotions_Sense = 1,                  // Identifying feelings in self and others.
        Emotions_Inclusiveness = 2,          // Acting kindly and including everyone.

        // --- Attention
        Attention_Divided = 3,               // Handling multiple tasks or inputs simultaneously.
        Attention_Selective = 4,             // Focusing on target while ignoring distractions.
        Attention_TaskSwitching = 5,         // Shifting focus quickly between rules/goals.
        Sustained_Attention = 6,             // Maintaining focus over extended time.

        // --- Motor & Perception ---
        Coordination_Timing = 7,             // Acting precisely at the right moment.
        Fine_Motor_Control = 8,              // Making small, precise hand/finger movements.
        FieldOfView = 9,                      // Noticing objects/hazards at the edges of vision.
        Visual_Discrimination = 10,          // Spotting differences; matching similar images.

        // --- Thinking & Reasoning
        Logical_Reasoning = 11,              // Using rules/evidence to reach conclusions.
        PatternRecognition = 12,             // Detecting regularities, sequences, repetitions.
        Planning = 13,                       // Deciding steps and order to reach a goal.
        Response_Inhibition = 14,            // Suppressing impulsive responses.

        // --- Processing
        ProcessingSpeed = 15,                // Working quickly while maintaining accuracy.

        // --- Memory
        Memory_Working = 16,                 // Holding small info chunks for short time.
        Memory_Sequencing = 17,              // Remembering order of items/events.
        Spatial_Recall = 18,                 // Remembering where things are in space.
        Auditory_Memory = 19,                // Remembering and repeating sounds/sequences.

        // --- Spatial Skills
        Spatial_Orientation = 20,            // Understanding directions/position in space.
        Spatial_Reasoning = 21,              // Mentally rotating/assembling shapes.
        Visualization = 22,                  // Imagining objects/actions mentally.

        // --- Language
        Reading_Comprehension = 23,          // Understanding meaning of written text.
        Vocabulary_Proficiency = 24,         // Knowing and using many words correctly.
        Word_VerbalFluency = 25,             // Speaking/naming quickly and clearly.

        // --- Math & Quantitative
        Math_NumericalCalculation = 26,      // Adding, subtracting, multiplying, dividing.
        Math_NumericalEstimation = 27,       // Approximating quantities/results.
        Math_ProbabilisticReasoning = 28,    // Judging chances; deciding under uncertainty.
        ProportionalReasoning = 29,          // Comparing ratios; scaling amounts.
        Math_Currency_Calculation = 30,      // Combining coins/notes to reach a target.

        // --- Association & Ordering ---
        Pairing_Association = 31,            // Matching items that belong together.
        Sequencing_Order = 32,               // Arranging steps/events correctly.

        // --- Music
        Rhythm_Sense = 33,                   // Keeping a beat; reproducing rhythms.

        // --- Knowledge
        General_Knowledge = 34               // Recalling facts from culture, science, daily life.
    }

}
