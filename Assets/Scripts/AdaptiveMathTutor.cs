using UnityEngine;

public static class AdaptiveMathTutor
{
    public static string MathHint(
        int a, int b, string operation,
        int selectedAnswer, int attempt)
    {
        bool addition = operation == "+";

        int first = addition ? a : Mathf.Max(a, b);
        int second = addition ? b : Mathf.Min(a, b);

        if (attempt == 1)
        {
            if (addition)
                return "Nice try! The plus sign means putting groups together. Start with " + first + " and add " + second + " more.";

            return "Good effort! The minus sign means taking away. Start with " + first + " and remove " + second + ".";
        }

        if (attempt == 2)
        {
            if (addition)
                return "Look at these two groups. Count all the stars together.\n\n"
                    + Stars(first) + "\n+\n" + Stars(second);

            return "Imagine these stars. Remove the crossed-out ones and count what remains.\n\n"
                + Stars(first - second)
                + " <color=#999999><s>"
                + Stars(second) + "</s></color>";
        }

        if (attempt == 3)
        {
            return addition
                ? "Start at " + first + ". Count forward " + second + " times. Use your fingers if you need to!"
                : "Start at " + first + ". Count backward " + second + " times. Take one small step at a time!";
        }

        if (attempt == 4)
        {
            int expected = addition
                ? first + second
                : first - second;

            return selectedAnswer < expected
                ? "Your answer is a little too small. Count carefully once more."
                : "Your answer is a little too large. Check each counting step again.";
        }

        return addition
            ? "Let's try a different way. Imagine " + first + " shells on the beach. Collect " + second + " more. How many shells do you have now?"
            : "Imagine " + first + " shells. Give " + second + " to a friend. How many shells are still with you?";
    }

    public static string ParityHint(int number, int attempt)
    {
        if (attempt == 1)
            return "Even numbers can be divided into pairs. Odd numbers have one object without a partner.";

        if (attempt == 2)
            return "Try making pairs using these stars.\n\n"
                + Stars(number)
                + "\nDoes every star have a partner?";

        if (attempt == 3)
        {
            string pairs = "";

            for (int i = 0; i < number / 2; i++)
                pairs += "[**] ";

            if (number % 2 != 0)
                pairs += "*";

            if (number == 0)
                pairs = "No objects";

            return "Look at the groups of two.\n\n"
                + pairs
                + "\nIs anything left without a partner?";
        }

        return "Try sharing " + number
            + " shells equally between two friends. Would any shell be left over?";
    }

    private static string Stars(int count)
    {
        if (count == 0)
            return "(none)";

        string result = "";

        for (int i = 0; i < count; i++)
            result += "* ";

        return result;
    }
}