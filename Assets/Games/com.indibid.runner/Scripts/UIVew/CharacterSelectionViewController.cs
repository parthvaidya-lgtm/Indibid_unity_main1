using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using com.indibid.runner.Events;
using com.indibid.runner.Core;
using System;
using System.Linq;

namespace com.indibid.runner.UI
{
    public class CharacterSelectionViewController : ViewController
    {
        public GameObject[] characters;
        public Transform centerPosition;
        public float moveDuration = 0.5f;
        public Button leftButton;
        public Button rightButton;
        public Button startButton;
        private int currentIndex = 0;
        private bool isMoving = false;

        private Vector2 swipeStart;
        private const float minSwipeDistance = 50f;

        public TMP_Dropdown myDropdown;
        private GameMode m_SelectedGameMode;

        private Coroutine autoConfirmCoroutine;
        [SerializeField] private float inactivityTimeout = 10f; // Time in seconds before auto-confirm
        [SerializeField] private TextMeshProUGUI timeoutText;

        private void Awake()
        {
            GameManager.s_Instance.GetCharacterSelectionReferences(ref characters, ref centerPosition);
            AddEnumOptionsToDropdown();
            myDropdown.onValueChanged.AddListener(OnDropdownValueChanged);

            foreach (var character in characters)
            {
                character.SetActive(false);
            }
        }

        public void AddEnumOptionsToDropdown()
        {
            List<string> enumOptions = new List<string>(Enum.GetNames(typeof(GameMode)));
            myDropdown.AddOptions(enumOptions);
        }

        private void OnDropdownValueChanged(int index)
        {
            string selectedOption = myDropdown.options[index].text;
            m_SelectedGameMode = (GameMode)Enum.Parse(typeof(GameMode), selectedOption);
        }

        private void OnEnable()
        {
            GSEventHandler.RegisterEvent(GameEvents.k_OnCharacterUIUpdate, EnableDefaultCharacter);
        }

        private void OnDisable()
        {
            GSEventHandler.UnregisterEvent(GameEvents.k_OnCharacterUIUpdate, EnableDefaultCharacter);
        }


        void Start()
        {
            leftButton.onClick.AddListener(MoveLeft);
            rightButton.onClick.AddListener(MoveRight);
            startButton.onClick.AddListener(ConfirmSelection);

            UpdateCharacterPositions();
        }

        public void EnableDefaultCharacter()
        {
            if (characters.Length > 0)
            {
                currentIndex = 0;

                // Activate the character
                characters[currentIndex].SetActive(true);
                characters[currentIndex].transform.parent.rotation = Quaternion.Euler(0, 70, 0);

                UpdateCharacterVisibility();
                StartAutoConfirmTimer(); // Start timer on enabling default character
            }
        }


        private void Update()
        {
            DetectSwipe();
        }

        private void StartAutoConfirmTimer()
        {
            // Stop any existing coroutine
            if (autoConfirmCoroutine != null)
            {
                StopCoroutine(autoConfirmCoroutine);
            }

            // Start a new auto-confirm coroutine
            autoConfirmCoroutine = StartCoroutine(AutoConfirmAfterDelay());
        }

        private IEnumerator AutoConfirmAfterDelay()
        {
            string timeout = "Game Starts In ";
            float i = inactivityTimeout;
            while (i > 0)
            {
                string time = i.ToString();
                timeoutText.text = timeout + time;
                yield return new WaitForSeconds(1);
                i--;
            }
            // for (int i = (int)inactivityTimeout; i == 0; i--)
            // {
            //     yield return new WaitForSeconds(1);
            //     
            // }
            //yield return new WaitForSeconds(inactivityTimeout);

            ConfirmSelection(); // Automatically confirm the current selection
        }

        private void DetectSwipe()
        {
            if (Input.GetMouseButtonDown(0))
            {
                swipeStart = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0))
            {
                Vector2 swipeEnd = (Vector2)Input.mousePosition - swipeStart;

                if (Mathf.Abs(swipeEnd.x) >= minSwipeDistance)
                {
                    StartAutoConfirmTimer(); // Restart timer
                    if (swipeEnd.x > 0)
                        MoveRight();
                    else
                        MoveLeft();
                }
            }
        }

        public void MoveLeft()
        {
            if (isMoving) return;
            StartAutoConfirmTimer(); // Restart timer
            currentIndex = (currentIndex - 1 + characters.Length) % characters.Length;
            StartCoroutine(SmoothTransition(1)); // Swipe right, character comes from left
        }

        public void MoveRight()
        {
            if (isMoving) return;
            StartAutoConfirmTimer(); // Restart timer
            currentIndex = (currentIndex + 1) % characters.Length;
            StartCoroutine(SmoothTransition(-1)); // Swipe left, character comes from right
        }


        public void ConfirmSelection()
        {
            if (autoConfirmCoroutine != null)
            {
                StopCoroutine(autoConfirmCoroutine); // Stop timer to avoid unintended calls
            }

            GSEventHandler.ExecuteEvent(GameEvents.k_OnCharacterSelected, currentIndex, (int)m_SelectedGameMode);
            this.gameObject.SetActive(false);
        }


        private IEnumerator SmoothTransition(int direction)
        {
            isMoving = true;

            // Disable the Start Button during the transition
            startButton.interactable = false;

            float elapsedTime = 0f;

            GameObject currentCharacter = characters[currentIndex];
            GameObject previousCharacter =
                characters[(currentIndex - direction + characters.Length) % characters.Length];

            // Position the incoming character off-screen based on the swipe direction
            currentCharacter.transform.localPosition = new Vector3(-direction * 10f, centerPosition.localPosition.y,
                centerPosition.localPosition.z);
            currentCharacter.SetActive(true);
            previousCharacter.SetActive(true);

            Vector3 startCurrentPos = currentCharacter.transform.localPosition;
            Vector3 startPreviousPos = previousCharacter.transform.localPosition;

            Vector3 endCurrentPos = centerPosition.localPosition;
            Vector3 endPreviousPos = new Vector3(direction * 10f, centerPosition.localPosition.y,
                centerPosition.localPosition.z);

            while (elapsedTime < moveDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / moveDuration;

                // Move the characters towards the end positions
                currentCharacter.transform.localPosition = Vector3.Lerp(startCurrentPos, endCurrentPos, t);
                previousCharacter.transform.localPosition = Vector3.Lerp(startPreviousPos, endPreviousPos, t);

                yield return null;
            }

            // Snap to final positions and disable the previous character
            currentCharacter.transform.localPosition = endCurrentPos;
            previousCharacter.SetActive(false);

            isMoving = false;

            // Re-enable the Start Button after the transition completes
            startButton.interactable = true;

            UpdateCharacterVisibility();
        }


        private void UpdateCharacterVisibility()
        {
            for (int i = 0; i < characters.Length; i++)
            {
                characters[i].SetActive(i == currentIndex);
            }
        }

        private void UpdateCharacterPositions()
        {
            for (int i = 0; i < characters.Length; i++)
            {
                var pos = characters[i].transform.localPosition;
                pos.x = i < currentIndex ? centerPosition.localPosition.x - 10f :
                    i > currentIndex ? centerPosition.localPosition.x + 10f : centerPosition.localPosition.x;
                characters[i].transform.localPosition = pos;
            }
        }
    }
}