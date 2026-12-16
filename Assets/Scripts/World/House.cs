using StarterAssets;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class House : MonoBehaviour
{
    [SerializeField] private Vector3 distancePositionOffset;

    [Space]
    [SerializeField] private Sprite runIcon;
    [SerializeField] private float rangeUntilRunPrompt;
    private bool _canShowRunPrompt;
    private bool _displayedRunPrompt;

    [Space]
    [SerializeField] private float insideHouseRange;
    private bool _insideHouse;

    private FirstPersonController _player;
    private InputAction _sprintAction;

    private bool _isSprinting;
    private float _timeHeldSprint;

    private IEnumerator Start()
    {
        _player = FirstPersonController.Instance;

        _sprintAction = InputSystem.actions.FindAction(_player.SprintActionName);

        yield return new WaitForSeconds(5);

        _canShowRunPrompt = true;

        _sprintAction.performed += SprintPerformed;
        _sprintAction.canceled += SprintCanceled;
    }

    private void OnDestroy()
    {
        _sprintAction.performed -= SprintPerformed;
        _sprintAction.canceled -= SprintCanceled;
    }

    private void Update()
    {
        float dist = Vector3.Distance(transform.position + distancePositionOffset, _player.transform.position);

        if (_canShowRunPrompt)
        {
            if (_isSprinting)
            {
                _timeHeldSprint += Time.deltaTime;
            }
            else
            {
                _timeHeldSprint = 0;
            }

            if (_timeHeldSprint >= 2)
            {
                _canShowRunPrompt = false;

                if (_displayedRunPrompt)
                {
                    AdditionalButtonPrompt.Disappear();
                }

                _sprintAction.performed -= SprintPerformed;
                _sprintAction.canceled -= SprintCanceled;
            }

            if (!_displayedRunPrompt && dist >= rangeUntilRunPrompt)
            {
                _displayedRunPrompt = true;

                AdditionalButtonPrompt.Appear(runIcon, "Hold SHIFT to run");
            }
        }

        bool insideHouse = dist <= insideHouseRange;

        if (_insideHouse != insideHouse)
        {
            _insideHouse = insideHouse;

            FMODUnity.RuntimeManager.StudioSystem.setParameterByName("InsideHouse", _insideHouse ? 1 : 0);
        }
    }

    private void SprintPerformed(InputAction.CallbackContext ctx)
    {
        _isSprinting = true;
    }

    private void SprintCanceled(InputAction.CallbackContext ctx)
    {
        _isSprinting = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + distancePositionOffset, rangeUntilRunPrompt);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + distancePositionOffset, insideHouseRange);
    }
}
