using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using UnityEngine.UIElements;
public class HudBlockControler : MonoBehaviour
{
    public int waitingCloseingChildren;

    public bool startOpen = true;

    public bool isOpen = false;

    public bool _isSetOpen = false;
    private bool _parentOpen = true;

    public bool _opening;
    public bool _closing;

    private bool _awaiting => _opening || _closing;

    private Coroutine _openCoroutine;
    private Coroutine _closeCoroutine;


    public float OpenTimeOffset;
    public float CloseTimeOffset;
    




    public UnityEvent<bool> Event_ToggleOpen = new();
    public UnityEvent<bool> Event_ToggleOpen_Visuals = new();


    public bool testBtn = false;

    private HudBlockControler parent;

    private void Start()
    {
        isOpen = false;
        _isSetOpen = false;
        if (startOpen)
            OpenHudBlock();
    }

    private void OnEnable()
    {
        SubscribeToParrent(true);
    }

    private void OnDisable()
    {
        SubscribeToParrent(false);
    }

    private void SubscribeToParrent(bool toggle)
    {
        var parents = GetComponentsInParent<HudBlockControler>(true);

        HudBlockControler first_parent = null;

        foreach (var parent in parents)
        {
            if(parent != this)
            {
                first_parent = parent;
                break;
            }
        }
        this.parent = first_parent;

        if(parent == null)
        {
            _parentOpen = true;
            return;

        }

        if (toggle)
            first_parent?.Event_ToggleOpen?.AddListener(OnParentToggle);
        else
            first_parent?.Event_ToggleOpen?.RemoveListener(OnParentToggle);

        _parentOpen = first_parent.isOpen;

    }
    public void OpenHudBlock()
    {
        if (_isSetOpen) return;
        _isSetOpen = true;

        if (!_parentOpen)
            return;

        DoOpenHudBlock();
    }

    public void CloseHudBlock()
    {
        if (!_isSetOpen) return;
        _isSetOpen = false;

        if(!_parentOpen)
            return;

        DoCloseHudBlock();
    }

   
    private void DoOpenHudBlock()
    {
        if (_opening)
            return;

        if (_closing)
        {
            _closing = false;
            parent?.OnChildFinishClose();
            if (_closeCoroutine != null)
                StopCoroutine(_closeCoroutine);
        }

        _openCoroutine = StartCoroutine(OnOpenHudBlock());
    }

    private void DoCloseHudBlock()
    {
        if(_closing) return;

        if (_opening)
        {
            _opening = false;
            if (_openCoroutine != null)
                StopCoroutine(_openCoroutine);
        }

        _closeCoroutine = StartCoroutine(OnCloseHudBlock());
    }

    private IEnumerator OnOpenHudBlock()
    {
        _opening = true;
        

        yield return new WaitForSecondsRealtime(OpenTimeOffset);

        isOpen = true;
        Event_ToggleOpen.Invoke(true);
        Event_ToggleOpen_Visuals.Invoke(true);

        _opening = false;
    }

    private IEnumerator OnCloseHudBlock()
    {
        _closing = true;

        parent?.OnChildStartClose();



        Event_ToggleOpen.Invoke(false);

        yield return StartCoroutine(AwaitCloseingChilden());

        yield return new WaitForSecondsRealtime(CloseTimeOffset);


        isOpen = false;
        Event_ToggleOpen_Visuals.Invoke(false);

        _closing = false;

        parent?.OnChildFinishClose();
        
    }



    private void OnParentToggle(bool toggle)
    {
        if(toggle == _parentOpen)
            return;
        
        _parentOpen = toggle;

        if (toggle)
        {
            DoOpenHudBlock();
            return;
        }

        DoCloseHudBlock();
    }

   

    public void OnChildStartClose()
    {
        waitingCloseingChildren++;
    }

    public void OnChildFinishClose()
    {
        waitingCloseingChildren--;
    }

    private IEnumerator AwaitCloseingChilden()
    {


        while (waitingCloseingChildren > 0)
        {
            yield return null;
        }
        
    }


    private void FixedUpdate()
    {
        if(testBtn == true)
        {
            testBtn = false;

            if (!_isSetOpen)
                OpenHudBlock();
            else
                CloseHudBlock();

        }
    }
}
