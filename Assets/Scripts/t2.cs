using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class t2 : MonoBehaviour
{
    [SerializeField] private GameObject one, two, three, four, five, six, seven, eight, nine, ten, eleven, twelve, thirteen, fourteen, fifthteen, sixteen, seventeen, eighteen, nineteen, twenty, twentyone, twentytwo, twentythree, twentyfour, twentyfive, final;
    private int social = 0;
    [SerializeField] private GameObject Snake, sheep, rabbit;
    [SerializeField] private GameObject r1, r2, r3;
    [SerializeField] private Text description;

    public void one1()
    {
        social += 2;
        one.SetActive(false);
        two.SetActive(true);
    }
    public void one2()
    {
        social += 1;
        one.SetActive(false);
        two.SetActive(true);
    }
    public void one3()
    {
        one.SetActive(false);
        two.SetActive(true);
    }
    public void one4()
    {
        social--;
        one.SetActive(false);
        two.SetActive(true);
    }


    public void two1()
    {
       
        two.SetActive(false);
        three.SetActive(true);
    }
    public void two2()
    {
       
        two.SetActive(false);
        three.SetActive(true);
    }
    public void two3()
    {
        
        two.SetActive(false);
        three.SetActive(true);
    }
    public void two4()
    {
       
        two.SetActive(false);
        three.SetActive(true);
    }


    public void three1()
    {
        social += 2;
        three.SetActive(false);
        four.SetActive(true);
    }
    public void three2()
    {
        social--;
        three.SetActive(false);
        four.SetActive(true);
    }
    public void three3()
    {
        social += 1;
        three.SetActive(false);
        four.SetActive(true);
    }
    


    public void four1()
    {
        social++;
        four.SetActive(false);
        five.SetActive(true);
    }
    public void four2()
    {
        social--;
        four.SetActive(false);
        five.SetActive(true);
    }
    


    public void five1()
    {
        five.SetActive(false);
        six.SetActive(true);
    }
    public void five2()
    {
        five.SetActive(false);
        six.SetActive(true);
    }
   


    public void six1()
    {
        social += 2;
        six.SetActive(false);
        seven.SetActive(true);
    }
    public void six2()
    {
        social += 1;
        six.SetActive(false);
        seven.SetActive(true);
    }
    public void six3()
    {
        six.SetActive(false);
        seven.SetActive(true);
    }
    public void six4()
    {
        social -= 1;
        six.SetActive(false);
        seven.SetActive(true);
    }


    public void seven1()
    {
        seven.SetActive(false);
        eight.SetActive(true);
    }
    public void seven2()
    {
        seven.SetActive(false);
        eight.SetActive(true);
    }
    public void seven3()
    {
        seven.SetActive(false);
        eight.SetActive(true);
    }
    public void seven4()
    {
        seven.SetActive(false);
        eight.SetActive(true);
    }


    public void eight1()
    {
        eight.SetActive(false);
        nine.SetActive(true);
    }
    public void eight2()
    {
        eight.SetActive(false);
        nine.SetActive(true);
    }
    public void eight3()
    {
        eight.SetActive(false);
        nine.SetActive(true);
    }
    


    public void nine1()
    {
        nine.SetActive(false);
        ten.SetActive(true);
    }
    public void nine2()
    {
        social++;
        nine.SetActive(false);
        ten.SetActive(true);
    }
    public void nine3()
    {
        social--;
        nine.SetActive(false);
        ten.SetActive(true);
    }
    


    public void ten1()
    {
        ten.SetActive(false);
        eleven.SetActive(true);
    }
    public void ten2()
    {
        ten.SetActive(false);
        eleven.SetActive(true);
    }
    public void ten3()
    {
        ten.SetActive(false);
        eleven.SetActive(true);
    }
    public void ten4()
    {
        ten.SetActive(false);
        eleven.SetActive(true);
    }


    public void eleven1()
    {
        social++;
        eleven.SetActive(false);
        twelve.SetActive(true);
    }
    public void eleven2()
    {
        eleven.SetActive(false);
        twelve.SetActive(true);
    }
    public void eleven3()
    {
        social--;
        eleven.SetActive(false);
        twelve.SetActive(true);
    }
   


    public void twelve1()
    {
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }
    public void twelve2()
    {
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }
    public void twelve3()
    {
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }
    public void twelve4()
    {
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }


    public void trirteen1()
    {
        social++;
        thirteen.SetActive(false);
        fourteen.SetActive(true);
    }
    public void trirteen2()
    {
        thirteen.SetActive(false);
        fourteen.SetActive(true);
    }
    public void trirteen3()
    {
        social--;
        thirteen.SetActive(false);
        fourteen.SetActive(true);
    }
    


    public void fourteen1()
    {
        social++;
        fourteen.SetActive(false);
        fifthteen.SetActive(true);
    }
    public void fourteen2()
    {
        fourteen.SetActive(false);
        fifthteen.SetActive(true);
    }
    public void fourteen3()
    {
        social--;
        fourteen.SetActive(false);
        fifthteen.SetActive(true);
    }
   


    public void fifthteen1()
    {
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }
    public void fifthteen2()
    {
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }
    public void fifthteen3()
    {
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }
    public void fifthteen4()
    {
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }


    public void sixteen1()
    {
        social++;
        sixteen.SetActive(false);
        seventeen.SetActive(true);
    }
    public void sixteen2()
    {
        sixteen.SetActive(false);
        seventeen.SetActive(true);
    }
    public void sixteen3()
    {
        social--;
        sixteen.SetActive(false);
        seventeen.SetActive(true);
    }
    


    public void seventeen1()
    {
        social++;
        seventeen.SetActive(false);
        eighteen.SetActive(true);
    }
    public void seventeen2()
    {
        seventeen.SetActive(false);
        eighteen.SetActive(true);
    }
    public void seventeen3()
    {
        social--;
        seventeen.SetActive(false);
        eighteen.SetActive(true);
    }
    


    public void eighteen1()
    {
        social++;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }
    public void eighteen2()
    {

        social++;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }
    public void eighteen3()
    {

        social++;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }
    public void eighteen4()
    {
        social--;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }


    public void nineteen1()
    {
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }
    public void nineteen2()
    {
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }
    public void nineteen3()
    {
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }
    public void nineteen4()
    {
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }


    public void twenty1()
    {
       
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }
    public void twenty2()
    {
       
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }
    public void twenty3()
    {
        
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }
    public void twenty4()
    {
       
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }


    public void twentyone1()
    {
        social--;
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }
    public void twentyone2()
    {
       
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }
    public void twentyone3()
    {
        social++;
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }
    public void twentyone4()
    {
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }


    public void twentytwo1()
    {
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }
    public void twentytwo2()
    {
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }
    public void twentytwo3()
    {
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }
    public void twentytwo4()
    {
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }


    public void twentythree1()
    {
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }
    public void twentythree2()
    {
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }
    public void twentythree3()
    {
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }
    public void twentythree4()
    {
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }


    public void twentyfour1()
    {
        twentyfour.SetActive(false);
        twentyfive.SetActive(true);
    }
    public void twentyfour2()
    {
        twentyfour.SetActive(false);
        twentyfive.SetActive(true);
    }
    public void twentyfour3()
    {
        twentyfour.SetActive(false);
        twentyfive.SetActive(true);
    }
    public void twentyfour4()
    {
        twentyfour.SetActive(false);
        twentyfive.SetActive(true);
    }

    public void twentyfive1()
    {
        twentyfive.SetActive(false);
        final.SetActive(true);
    }

    public void toMenu()
    {
        SceneManager.LoadScene(0);
    }

    private void Update()
    {
        if(social < 0)
        {
            Snake.SetActive(false);
            sheep.SetActive(true);
            rabbit.SetActive(false);
            r1.SetActive(true);
            r2.SetActive(false);
            r3.SetActive(false);
        } else if (social < 7)
        {
            sheep.SetActive(false);
            Snake.SetActive(true);
            rabbit.SetActive(false);
            r1.SetActive(false);
            r2.SetActive(true);
            r3.SetActive(false);

        } else if(social >= 7)
        {
            sheep.SetActive(false);
            Snake.SetActive(false);
            rabbit.SetActive(true);
            r1.SetActive(false);
            r2.SetActive(false);
            r3.SetActive(true);

        }
    }
}
