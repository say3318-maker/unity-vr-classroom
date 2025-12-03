using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShapeLabUIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject welcomePanel;
    public GameObject modeSelectPanel;
    public GameObject panel2D;
    public GameObject panel3D;
    public GameObject formulaPanel;
    public GameObject exercisePanel;

    [Header("Text Elements")]
    public TextMeshProUGUI shapeSelectTitle;
    public TextMeshProUGUI formulaTitle;
    public TextMeshProUGUI formulaBody;

    [Header("Shape Image Area")]
    public Image shapeImage;

    [Header("2D Shape Sprites")]
    public Sprite squareSprite;
    public Sprite rectangleSprite;
    public Sprite triangleSprite;
    public Sprite circleSprite;

    [Header("3D Shape Sprites")]
    public Sprite cubeSprite;
    public Sprite cuboidSprite;
    public Sprite sphereSprite;
    public Sprite cylinderSprite;

    [Header("Exercise UI")]
    public TextMeshProUGUI exerciseTitle;
    public TextMeshProUGUI exerciseQuestion;
    public TMP_InputField exerciseAnswerInput;
    public TextMeshProUGUI exerciseFeedback;
    public TextMeshProUGUI scoreText;
    public Button checkAnswerButton;
    public Button nextQuestionButton;

    // ---------- internal state ----------
    private bool lastWas3D = false;

    private string currentShapeKey = "";
    private int currentQuestionIndex = 0;

    private bool shapeCompleted = false;

    // score per shape (resets when you pick a new shape)
    private int shapeScore = 0;

    private struct Q
    {
        public string question;
        public float answer;
        public string hint;

        public Q(string q, float a, string h)
        {
            question = q;
            answer = a;
            hint = h;
        }
    }

    // Question sets
    private Q[] squareQs;
    private Q[] rectangleQs;
    private Q[] triangleQs;
    private Q[] circleQs;

    private Q[] cubeQs;
    private Q[] cuboidQs;
    private Q[] sphereQs;
    private Q[] cylinderQs;

    void Awake()
    {
        squareQs = new Q[]
        {
            new Q("A square has side length 5 units.\nWhat is its area?", 25f, "Use A = s × s."),
            new Q("A square has side length 7 units.\nWhat is its perimeter?", 28f, "Use P = 4s."),
            new Q(@"Your classroom is being renovated. Each floor tile is a square with side length 40 cm. You have a 4 m × 4 m area to cover.
Task: Calculate the number of tiles you need and find the total cost if each tile costs $1.50? ",
150f,
"Convert 40 cm to 0.4 m, find tiles needed, then multiply by 1.50. Enter the total cost.")
        };

        rectangleQs = new Q[]
        {
            new Q("A rectangle has length 6 and width 2.\nWhat is its perimeter?", 16f, "Use P = 2(l + w)."),
            new Q("A rectangle has length 5 and width 3.\nWhat is its area?", 15f, "Use A = l × w."),
            new Q(@"The school garden is a rectangular patch measuring 12 m by 8 m.
Task:What is the total area?If each flower needs 0.5 m² of space, how many flowers can be planted?
Enter the number of flowers:",
192f,
"Area = 12×8, then divide by 0.5.")
        };

        triangleQs = new Q[]
        {
            new Q("A triangle has base 8 and height 4.\nWhat is its area?", 16f, "Use A = 1/2 × b × h."),
            new Q("A triangle has sides 3, 4, 5.\nWhat is its perimeter?", 12f, "Add all sides."),
            new Q(@"A small piece of land behind the school is shaped like a triangle with a base of 20m and height 15m
Task:Find the area. A farmer wants to plant grass, each bag covers 25 m², how many bags are needed?
Enter the number of bags:",
6f,
"Area = 1/2 × b × h, then divide by 25.")
        };

        circleQs = new Q[]
        {
            new Q("A circle has radius 2. Use π = 3.14.\nWhat is its circumference?", 12.56f, "Use C = 2πr."),
            new Q("A circle has radius 3. Use π = 3.14.\nWhat is its area?", 28.26f, "Use A = πr²."),
            new Q(@"A circular fountain has a radius of 3 m.You want to paint the circular border around it, which is 1 m wide.
Task:Find the area of the border (ring).How many paint buckets are needed if each bucket covers 10 m²? (Use π = 3.14)
Enter the number of buckets needed",
3f,
"Ring area = π(R² − r²), then divide by 10 and round up.")
        };

        cubeQs = new Q[]
        {
            new Q("A cube has edge length 3.\nWhat is its volume?", 27f, "Use V = a³."),
            new Q("A cube has edge length 2.\nWhat is its surface area?", 24f, "Use A = 6a²."),
            new Q(@"A classroom cupboard has dimensions:Length = 1.5 m, Width = 0.5 m, Height = 2 m. Each storage box has a volume of 0.1 m³.

Task:How many storage boxes of 0.1 m³ fit inside the cupboard?
Enter the number of boxes:",
        15f,
@"1) Cupboard volume = l × w × h = 1.5 × 0.5 × 2 = 1.5 m³
2) Boxes = 1.5 ÷ 0.1 = 15")
        };

        cuboidQs = new Q[]
        {
            new Q("A cuboid has l=5, w=2, h=3.\nWhat is its volume?", 30f, "Use V = lwh."),
            new Q("A cuboid has l=4, w=3, h=2.\nWhat is its surface area?", 52f, "Use A = 2(lw + lh + wh)."),
            new Q(@"A classroom cupboard has dimensions:Length = 1.5 m, Width = 0.5 m, Height = 2 m. Each storage box has a volume of 0.1 m³.

Task:How many storage boxes of 0.1 m³ fit inside the cupboard?
Enter the number of boxes:",
        15f,
@"1) Cupboard volume = l × w × h = 1.5 × 0.5 × 2 = 1.5 m³
2) Boxes = 1.5 ÷ 0.1 = 15")
        };

        sphereQs = new Q[]
        {
            new Q("A sphere has radius 1. Use π = 3.14.\nWhat is its surface area?", 12.56f, "Use A = 4πr²."),
            new Q("A sphere has radius 2. Use π = 3.14.\nWhat is its surface area?", 50.24f, "Use A = 4πr²."),
            new Q(@"A soccer ball has radius = 11 cm.An air pump adds 200 cm³ per pump.
Task:How many pumps are required to inflate the ball fully? (Use π = 3.14.)
Enter the number of pumps.(Round up):",
        28f,
@"1) Volume = (4/3)πr³ = (4/3) × 3.14 × 11³
2) 11³ = 1331 → Volume ≈ (4/3) × 3.14 × 1331 ≈ 5572.45 cm³
3) Pumps = 5572.45 ÷ 200 = 27.86 → round up = 28")
        };

        cylinderQs = new Q[]
        {
            new Q("A cylinder has r=2, h=3. Use π = 3.14.\nWhat is its volume? (2 d.p.)", 37.68f, "Use V = πr²h."),
            new Q("A cylinder has r=1, h=5. Use π = 3.14.\nWhat is its volume? (2 d.p.)", 15.70f, "Use V = πr²h."),
            new Q(@"A cylindrical bottle has:Radius = 4 cm, Height = 20 cm. Use π = 3.14. (1 cm³ = 1 ml). You drink 250 ml per break.
Task:How many full breaks will the water last?
Enter the number of full breaks:",
 4f,
@"1) Volume = πr²h = 3.14 × 4² × 20 = 3.14 × 16 × 20 = 1004.8 ml
2) Breaks = 1004.8 ÷ 250 = 4.019... → 4 full breaks")
        };
    }

    void Start()
    {
        ShowWelcome();
        UpdateScoreUI();
        if (nextQuestionButton != null) nextQuestionButton.gameObject.SetActive(false);
    }

    // ========================= NAV =========================

    public void OnStartButtonPressed()
    {
        welcomePanel.SetActive(false);
        modeSelectPanel.SetActive(true);
        panel2D.SetActive(false);
        panel3D.SetActive(false);
        formulaPanel.SetActive(false);
        exercisePanel.SetActive(false);
    }

    public void BackToWelcomeScreen() => ShowWelcome();

    private void ShowWelcome()
    {
        welcomePanel.SetActive(true);
        modeSelectPanel.SetActive(false);
        panel2D.SetActive(false);
        panel3D.SetActive(false);
        formulaPanel.SetActive(false);
        exercisePanel.SetActive(false);
    }

    public void On2DButtonPressed()
    {
        modeSelectPanel.SetActive(false);
        panel2D.SetActive(true);
        panel3D.SetActive(false);
        formulaPanel.SetActive(false);
        exercisePanel.SetActive(false);
        shapeSelectTitle.text = "CHOOSE A 2D SHAPE";
    }

    public void On3DButtonPressed()
    {
        modeSelectPanel.SetActive(false);
        panel2D.SetActive(false);
        panel3D.SetActive(true);
        formulaPanel.SetActive(false);
        exercisePanel.SetActive(false);
        shapeSelectTitle.text = "CHOOSE A 3D SHAPE";
    }

    public void BackToModeSelect()
    {
        welcomePanel.SetActive(false);
        modeSelectPanel.SetActive(true);
        panel2D.SetActive(false);
        panel3D.SetActive(false);
        formulaPanel.SetActive(false);
        exercisePanel.SetActive(false);
    }

    public void BackFromFormulaToShapes()
    {
        formulaPanel.SetActive(false);
        exercisePanel.SetActive(false);

        if (lastWas3D)
        {
            panel3D.SetActive(true);
            panel2D.SetActive(false);
        }
        else
        {
            panel2D.SetActive(true);
            panel3D.SetActive(false);
        }
    }

    // ========================= SHAPE -> FORMULA =========================

    public void OnSquare2DSelected() => OpenShapeFormula("Square", false, "SQUARE",
        @"A square is a shape with 4 equal sides and 4 right angles (each corner is 90 degrees). All sides are the same length, and opposite sides are parallel.
Area:
A = s^2
Where s = side length

Perimeter:
P = 4s",
    @"Example:
s = 4
P = 16
A = 16",
        squareSprite);

    public void OnRectangle2DSelected() => OpenShapeFormula("Rectangle", false, "RECTANGLE",
       @"A rectangle has 4 sides and 4 right angles. Opposite sides are equal and parallel, but not all sides must be equal like a square.
Area
A=l×w
Where
l = length, w = width

Perimeter
P=2(l+w)",
@"Example:l = 5 & w = 3
P = 16
A = 15",
        rectangleSprite);

    public void OnTriangle2DSelected() => OpenShapeFormula("Triangle", false, "TRIANGLE",
         @"A triangle is a shape with 3 sides and 3 angles. The sum of all angles inside a triangle is always 180°.Triangles can look different (tall, wide, slanted), but they are always made of 3 straight sides.
Area
A=½×b×h
Where b = base & h = height (perpendicular to base)

Perimeter
P=a+b+c
Where a, b, c = the three side lengths",
@"Example:
b = 8 & h = 4
A = 16",
        triangleSprite);

    public void OnCircle2DSelected() => OpenShapeFormula("Circle", false, "CIRCLE",
          @"A circle is a perfectly round 2D shape. It has no straight sides or corners. Every point on the circle is the same distance from the center — this distance is called the radius.
Area
A=πr2
Where r = radius

Circumference (Perimeter of a circle)
C=2πr",
@"Example:
r = 2
π = 3.14
C = 12.56",
        circleSprite);

    public void OnCube3DSelected() => OpenShapeFormula("Cube", true, "CUBE",
             @"A cube is a 3D shape with 6 equal square faces. All edges have the same length (s).
Surface Area (outside area):
SA = 6s^2
Where s = edge length

Volume (space inside):
V = s^3",
    @"Example: s = 3
SA = 54
V = 27",
        cubeSprite);

    public void OnCuboid3DSelected() => OpenShapeFormula("Cuboid", true, "CUBOID",
         @"A cuboid (rectangular prism) is a 3D box shape with 6 rectangular faces. Opposite faces are equal.
Surface Area:
SA = 2(lw + lh + wh)
Where l = length, w = width, h = height

Volume:
V = l×w×h",
    @"Example: l = 5, w = 3, h = 2
SA = 62
V = 30",
        cuboidSprite);

    public void OnSphere3DSelected() => OpenShapeFormula("Sphere", true, "SPHERE",
        @"A sphere is a perfectly round 3D shape (like a ball). Every point on the surface is the same distance from the center (radius r).
Surface Area:
SA = 4πr^2
Where r = radius

Volume:
V = (4/3)πr^3",
    @"Example: r = 2 (π = 3.14)
SA = 50.24
V ≈ 33.49",
        sphereSprite);

    public void OnCylinder3DSelected() => OpenShapeFormula("Cylinder", true, "CYLINDER",
       @"A cylinder is a 3D shape with 2 circular ends and one curved side (like a soda can). It has radius r and height h.
Total Surface Area:
SA = 2πr(r + h)= (2πr^2 + 2πrh)
Where r = radius, h = height

Volume:
V = πr^2h",
    @"Example: r = 2, h = 5 (π = 3.14)
SA = 87.92
V = 62.8",
        cylinderSprite);

    private void OpenShapeFormula(string key, bool is3D, string title, string body, string example, Sprite sprite)
    {
        currentShapeKey = key;
        currentQuestionIndex = 0;
        shapeCompleted = false;
        lastWas3D = is3D;

        // reset score for this shape
        shapeScore = 0;
        UpdateScoreUI();

        panel2D.SetActive(false);
        panel3D.SetActive(false);
        formulaPanel.SetActive(true);
        exercisePanel.SetActive(false);

        formulaTitle.text = title;
        formulaBody.text = body + "\n\n" + example;

        if (shapeImage != null)
        {
            shapeImage.enabled = sprite != null;
            if (sprite != null) shapeImage.sprite = sprite;
        }

        if (nextQuestionButton != null) nextQuestionButton.gameObject.SetActive(false);
        if (exerciseFeedback != null) exerciseFeedback.text = "";
        if (exerciseAnswerInput != null) exerciseAnswerInput.text = "";

        if (checkAnswerButton != null) checkAnswerButton.interactable = true;
    }

    // ========================= FORMULA -> EXERCISE =========================
    public void GoToExercise()
    {
        formulaPanel.SetActive(false);
        exercisePanel.SetActive(true);

        shapeCompleted = false;
        if (checkAnswerButton != null) checkAnswerButton.interactable = true;

        if (nextQuestionButton != null) nextQuestionButton.gameObject.SetActive(false);

        if (exerciseFeedback != null) exerciseFeedback.text = "";
        if (exerciseAnswerInput != null) exerciseAnswerInput.text = "";

        LoadCurrentQuestion();
        UpdateScoreUI();
    }

    public void BackFromExerciseToFormula()
    {
        exercisePanel.SetActive(false);
        formulaPanel.SetActive(true);
    }

    // ========================= EXERCISES =========================

    public void CheckExerciseAnswer()
    {
        if (exerciseAnswerInput == null) return;

        if (shapeCompleted)
            return;

        string input = exerciseAnswerInput.text.Trim();
        if (string.IsNullOrEmpty(input))
        {
            exerciseFeedback.text = "Please enter a number.";
            return;
        }

        if (!float.TryParse(input, out float userValue))
        {
            exerciseFeedback.text = "That doesn't look like a number.";
            return;
        }

        Q[] set = GetQuestionSetForCurrentShape();
        Q q = set[currentQuestionIndex];

        // tolerance (accepts close decimals)
        bool correct = Mathf.Abs(userValue - q.answer) < 0.1f;

        if (!correct)
        {
            exerciseFeedback.text = "Not correct. Try again.\n Hint: " + q.hint;
            if (nextQuestionButton != null) nextQuestionButton.gameObject.SetActive(false);
            return;
        }

        // correct!
        shapeScore++;
        UpdateScoreUI();

        // LAST QUESTION?
        if (currentQuestionIndex >= set.Length - 1)
        {
            shapeCompleted = true;

            exerciseFeedback.text =
                "Excellent! You have completed this shape.\nProceed to the next shape.";

            if (nextQuestionButton != null)
            {
                nextQuestionButton.gameObject.SetActive(true);
                SetNextButtonText("NEXT SHAPE");
            }

            if (checkAnswerButton != null)
                checkAnswerButton.interactable = false;

            return;
        }

        // not last question -> show NEXT
        exerciseFeedback.text = "Correct! Well done.";
        if (nextQuestionButton != null)
        {
            nextQuestionButton.gameObject.SetActive(true);
            SetNextButtonText("NEXT");
        }
    }

    public void NextQuestion()
    {
        if (exerciseAnswerInput != null) exerciseAnswerInput.text = "";
        if (exerciseFeedback != null) exerciseFeedback.text = "";

        // If completed -> go back to the shape list
        if (shapeCompleted)
        {
            shapeCompleted = false;

            if (nextQuestionButton != null) nextQuestionButton.gameObject.SetActive(false);
            if (checkAnswerButton != null) checkAnswerButton.interactable = true;

            exercisePanel.SetActive(false);

            if (lastWas3D)
            {
                panel3D.SetActive(true);
                panel2D.SetActive(false);
            }
            else
            {
                panel2D.SetActive(true);
                panel3D.SetActive(false);
            }

            return;
        }

        // otherwise go to next question
        Q[] set = GetQuestionSetForCurrentShape();
        currentQuestionIndex = Mathf.Clamp(currentQuestionIndex + 1, 0, set.Length - 1);

        if (nextQuestionButton != null) nextQuestionButton.gameObject.SetActive(false);

        LoadCurrentQuestion();
    }

    private void LoadCurrentQuestion()
    {
        Q[] set = GetQuestionSetForCurrentShape();
        currentQuestionIndex = Mathf.Clamp(currentQuestionIndex, 0, set.Length - 1);
        Q q = set[currentQuestionIndex];

        if (exerciseTitle != null)
            exerciseTitle.text = $"{currentShapeKey} - Exercise ({currentQuestionIndex + 1}/{set.Length})";

        if (exerciseQuestion != null)
            exerciseQuestion.text = q.question;
    }

    private Q[] GetQuestionSetForCurrentShape()
    {
        switch (currentShapeKey)
        {
            case "Square": return squareQs;
            case "Rectangle": return rectangleQs;
            case "Triangle": return triangleQs;
            case "Circle": return circleQs;

            case "Cube": return cubeQs;
            case "Cuboid": return cuboidQs;
            case "Sphere": return sphereQs;
            case "Cylinder": return cylinderQs;
        }

        return squareQs;
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {shapeScore}/3";
    }

    private void SetNextButtonText(string txt)
    {
        if (nextQuestionButton == null) return;

        TextMeshProUGUI label = nextQuestionButton.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null) label.text = txt;
    }
}
