using System.Collections.Generic;

public enum StageScenes {
    DUNGEON1,
    DUNGEON2,
    JUNGLE1,
    JUNGLE2,
    ICECAVE1,
    ICECAVE2,
    END
}

public class SceneDictionary
{
    private readonly Dictionary<StageScenes, string> _scenes = new Dictionary<StageScenes, string>();
    private readonly Dictionary<StageScenes, string> _prettyPrintScenes = new Dictionary<StageScenes, string>();
    
    public SceneDictionary()
    {
        _scenes[StageScenes.DUNGEON1] = "Level 1";
        _scenes[StageScenes.DUNGEON2] = "TransitionArea1";
        _scenes[StageScenes.JUNGLE1] = "Level 2";
        _scenes[StageScenes.JUNGLE2] = "TransitionArea2";
        _scenes[StageScenes.ICECAVE1] = "Level 3";
        _scenes[StageScenes.ICECAVE2] = "TransitionArea3";
        
        _prettyPrintScenes[StageScenes.DUNGEON1] = "Dungeon";
        _prettyPrintScenes[StageScenes.DUNGEON2] = "Dungeon In-Between";
        _prettyPrintScenes[StageScenes.JUNGLE1] = "Jungle";
        _prettyPrintScenes[StageScenes.JUNGLE2] = "Jungle In-Between";
        _prettyPrintScenes[StageScenes.ICECAVE1] = "Ice Cave";
        _prettyPrintScenes[StageScenes.ICECAVE2] = "Ice Cave In-Between";
    }

    public string GetSceneName(StageScenes stage)
    {
        return _scenes[stage];
    }

    public string GetPrettyPrintScene(StageScenes stage)
    {
        return _prettyPrintScenes[stage];
    }
}
