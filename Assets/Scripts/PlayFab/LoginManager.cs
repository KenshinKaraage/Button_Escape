using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using Cysharp.Threading.Tasks;

public class LoginManager
{
    private static readonly string CUSTOMID_KEY = "PLAYFAB_CUSTOMID";
    private bool logined;
    // Start is called before the first frame update

    public async UniTask Login()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = LoadCustomID(),
            CreateAccount = true
        };

        logined = false;
        PlayFabClientAPI.LoginWithCustomID(request, OnLogin, OnError);
        await UniTask.WaitUntil(() => logined);
    }

    private void OnLogin(LoginResult result)
    {
        Debug.Log(result.LastLoginTime);
        logined = true;
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log($"error:{error}");
        logined = false;
    }

    private string LoadCustomID()
    {
        string id = PlayerPrefs.GetString(CUSTOMID_KEY);
        if (string.IsNullOrEmpty(id))
        {
            id = new IDGenerator().Generate();
            PlayerPrefs.SetString(CUSTOMID_KEY, id);
        }
        return id;
    }
}
