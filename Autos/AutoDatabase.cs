using System;
using TMPro;
using UnityEngine;

public class AutoDatabase : MonoBehaviour
{
    public Autostede[] autos;
    public AutoSocial[] socials;
    public AutoCollective[] collectives;
    public AutoFrame[] frames;
    public AutoModule[] modules;
    public AutoStyle[] styles;
    internal Autostede currAutostede;

    void Start()
    {
        currAutostede = GameObject.Find("Autostede").GetComponent<Autostede>();
    }

    public TMP_Dropdown moduleDropdown;
    public TMP_Text moduleName;
    public TMP_Text moduleDmg;
    public TMP_Text moduleDesc;
    public TMP_Text moduleAbility;
    public void UpdateModuleInfo()
    {
        int module = moduleDropdown.value - 1;
        if (module >= 0)
        {
            currAutostede.moduleOne = modules[module];

            moduleName.text = modules[module].name;
            string damage = modules[module].baseDmg.ToString();
            if (modules[module].specDmg != "") damage = damage + " : " + modules[module].specDmg;
            moduleDmg.text = damage;
            moduleDesc.text = modules[module].abilityDesc;
            moduleAbility.text = modules[module].abilityMech;
        }
        else
        {
            currAutostede.moduleOne = null;

            moduleName.text = "";
            moduleDmg.text = "";
            moduleDesc.text = "";
            moduleAbility.text = "";
        }
    }

    public TMP_Dropdown moduleStyleDropdown;
    public TMP_Text moduleStyleName;
    public TMP_Text moduleStyleDesc;
    public void UpdateModuleStyleInfo()
    {
        int modStyle = moduleStyleDropdown.value - 1;
        if (modStyle >= 0)
        {
            currAutostede.moduleOneStyle = styles[modStyle];
            
            moduleStyleName.text = styles[modStyle].name;
            moduleStyleDesc.text = styles[modStyle].prompt;
        }
        else
        {
            currAutostede.moduleOneStyle = null;

            moduleStyleName.text = "";
            moduleStyleDesc.text = "";
        }
    }

    public TMP_Dropdown frameDropdown;
    public TMP_Text frameName;
    public TMP_Text frameAnimal;
    public TMP_Text framePrompt;
    public TMP_Text frameAbility;
    public void UpdateFrameInfo()
    {
        int frame = frameDropdown.value - 1;
        if (frame >= 0)
        {
            currAutostede.frame = frames[frame];

            frameName.text = frames[frame].name;
            frameAnimal.text = frames[frame].defaultAnimal;
            framePrompt.text = frames[frame].description;
            frameAbility.text = frames[frame].ability;
        }
        else
        {
            currAutostede.frame = null;

            frameName.text = "";
            frameAnimal.text = "";
            framePrompt.text = "";
            frameAbility.text = "";
        }
    }
    public TMP_Dropdown frameStyleDropdown;
    public TMP_Text frameStyleName;
    public TMP_Text frameStyleDesc;
    public void UpdateFrameStyleInfo()
    {
        int frameStyle = frameStyleDropdown.value - 1;
        if (frameStyle >= 0)
        {
            currAutostede.frameStyle = styles[frameStyle];

            frameStyleName.text = styles[frameStyle].name;
            frameStyleDesc.text = styles[frameStyle].prompt;
        }
        else
        {
            currAutostede.frameStyle = null;

            frameStyleName.text = "";
            frameStyleDesc.text = "";
        }
    }

    public TMP_Dropdown socialDropdown;
    public TMP_Text socialName;
    public TMP_Text socialDesc;
    public void UpdateSocialInfo()
    {
        int social = socialDropdown.value - 1;
        if (social >= 0)
        {
            currAutostede.social = socials[social];

            socialName.text = socials[social].dynamic;
            socialDesc.text = socials[social].prompt;
        }
        else
        {
            currAutostede.social = null;

            socialName.text = "";
            socialDesc.text = "";
        }
    }

    public TMP_Dropdown collectiveDropdown;
    public TMP_Text collectiveName;
    public TMP_Text collectiveDesc;
    public void UpdateCollectiveInfo()
    {
        int collective = collectiveDropdown.value - 1;
        if (collective >= 0)
        {
            currAutostede.collective = collectives[collective];

            collectiveName.text = collectives[collective].name;
            collectiveDesc.text = collectives[collective].prompt;
        }
        else
        {
            currAutostede.collective = null;

            collectiveName.text = "";
            collectiveDesc.text = "";
        }
    }

    public void Randomize()
    {
        int randSocial = UnityEngine.Random.Range(0, socials.Length);
        socialDropdown.value = randSocial + 1;
        int randColl = UnityEngine.Random.Range(0, collectives.Length);
        collectiveDropdown.value = randColl + 1;
        int randFrame = UnityEngine.Random.Range(0, frames.Length);
        frameDropdown.value = randFrame + 1;
        int randFrameStyle = UnityEngine.Random.Range(0, styles.Length);
        frameStyleDropdown.value = randFrameStyle + 1;
        int randModule = UnityEngine.Random.Range(0, modules.Length);
        moduleDropdown.value = randModule + 1;
        int randModStyle = UnityEngine.Random.Range(0, styles.Length);
        moduleStyleDropdown.value = randModStyle + 1;
    }
}
