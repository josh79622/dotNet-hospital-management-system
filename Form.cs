using System;

public class Form
{
    private InputHandler[] inputs;
    private Action Callback;
    public float ratioOfWidth = 0.4f;  // the first input's start position

    public Form(InputHandler[] inputHandlers, Action Callback)
    {
        inputs = inputHandlers;
        this.Callback = Callback;

        /* Set up the callbacks */
        for (int i = 0; i < inputs.Length; i++)
        {
            if (i > 0)
            {
                inputs[i - 1].Callback = inputs[i].Activate;
            }
            if (i == inputs.Length - 1)
            {
                inputs[i].Callback = Callback;
            }
        }
    }

    /* this method put header and data together and render it out. */
	public void MakeAForm (int currentWidth)
	{
        int FirstNamePositionX = (int)(currentWidth * ratioOfWidth);
        int FirstNamePositionY = 14;

        string firstName = inputs[0].Name + ": ";

        for (int i = 0; i < inputs.Length; i++)
        {
            string name = inputs[i].Name + ": ";
            Console.SetCursorPosition(FirstNamePositionX + firstName.Length - name.Length, FirstNamePositionY + i);
            Console.Write(name);
            inputs[i].ResetPosition(FirstNamePositionX + firstName.Length, FirstNamePositionY + i);

        }
        for (int i = 0; i < inputs.Length; i++)
        {
            if (inputs[i].isActivated)
            {
                inputs[i].ReRender(FirstNamePositionX + firstName.Length, FirstNamePositionY + i);
            }
            if (i == 0 && !inputs[i].isActivated)
            {
                inputs[i].Activate();
            }
        }
    }
}
