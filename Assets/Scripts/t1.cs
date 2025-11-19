using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class t1 : MonoBehaviour
{
    //GameObject one1, one2, one3, one4, two1, two2, two3, two4, three1, three2, three3, three4, four1, four2, four3, four4, five1, five2, five3, five4, six1, six2, six3, six4, seven1, seven2, seven3, seven4, eight1, eight2, eight3, eight4, nine1, nine2, nine3, nine4, ten1, ten2, ten3, ten4, eleven1, eleven2, eleven3, eleven4, twelve1, twelve2, twelve3, twelve4, thirteen1, thirteen2, thirteen3, thirteen4, fourteen1, fourteen2, fourteen3, fourteen4, fifteen1, fifteen2, fifteen3, fifteen4, sixteen1, sixteen2, sixteen3, sixteen4, seventeen1, seventeen2, seventeen3, seventeen4, eighteen1, eighteen2, eighteen3, eighteen4, nineteen1;
    [SerializeField] private GameObject one, two, three, four, five, six, seven, eight, nine, ten, eleven, twelve, thirteen, fourteen, fifthteen, sixteen, seventeen, eighteen, nineteen, twenty, twentyone, twentytwo, twentythree, twentyfour, twentyfive, final;
    private int wolfcounter = 0, catcounter = 0, mousecounter = 0, foxcounter = 0, man = 0, woman = 0;
    [SerializeField] private Text description;
    [SerializeField] private GameObject catgirl, catboy, wolfgirl, wolfboy, foxgirl, foxboy, mousegirl, mouseboy;
    [SerializeField] private GameObject catgirlres, catboyres, wolfgirlres, wolfboyres, foxgirlres, foxboyres, mousegirlres, mouseboyres;
    public void Update()
    {

        counter();
    }

    public void one1()
    {
        woman = 1;
        one.SetActive(false);
        two.SetActive(true);
    }
    
    public void one4()
    {
        man = 1;
        one.SetActive(false);
        two.SetActive(true);
    }


    public void two1()
    {
        wolfcounter++;
        two.SetActive(false);
        three.SetActive(true);
    }
    public void two2()
    {
        catcounter++;
        two.SetActive(false);
        three.SetActive(true);
    }
    public void two3()
    {
        mousecounter++;
        two.SetActive(false);
        three.SetActive(true);
    }
    public void two4()
    {
        foxcounter++;
        two.SetActive(false);
        three.SetActive(true);
    }


    public void three1()
    {
        foxcounter++;
        three.SetActive(false);
        four.SetActive(true);
    }
    public void three2()
    {
        mousecounter++;
        three.SetActive(false);
        four.SetActive(true);
    }
    public void three3()
    {
        catcounter++;
        three.SetActive(false);
        four.SetActive(true);
    }
    public void three4()
    {
        wolfcounter++;
        three.SetActive(false);
        four.SetActive(true);
    }


    public void four1()
    {
        catcounter++;
        four.SetActive(false);
        five.SetActive(true);
    }
    public void four2()
    {
        wolfcounter++;
        four.SetActive(false);
        five.SetActive(true);
    }
    public void four3()
    {
        mousecounter++;
        four.SetActive(false);
        five.SetActive(true);
    }
    public void four4()
    {
        foxcounter++;
        four.SetActive(false);
        five.SetActive(true);
    }


    public void five1()
    {
        foxcounter++;
        five.SetActive(false);
        six.SetActive(true);
    }
    public void five2()
    {
        wolfcounter++;
        five.SetActive(false);
        six.SetActive(true);
    }
    public void five3()
    {
        catcounter++;
        five.SetActive(false);
        six.SetActive(true);
    }
    public void five4()
    {
        mousecounter++;
        five.SetActive(false);
        six.SetActive(true);
    }


    public void six1()
    {
        wolfcounter++;
        six.SetActive(false);
        seven.SetActive(true);
    }
    public void six2()
    {
        foxcounter++;
        six.SetActive(false);
        seven.SetActive(true);
    }
    public void six3()
    {
        catcounter++;
        six.SetActive(false);
        seven.SetActive(true);
    }
    public void six4()
    {
        mousecounter++;
        six.SetActive(false);
        seven.SetActive(true);
    }


    public void seven1()
    {
        catcounter++;
        seven.SetActive(false);
        eight.SetActive(true);
    }
    public void seven2()
    {
        foxcounter++;
        seven.SetActive(false);
        eight.SetActive(true);
    }
    public void seven3()
    {
        wolfcounter++;
        seven.SetActive(false);
        eight.SetActive(true);
    }
    public void seven4()
    {
        mousecounter++;
        seven.SetActive(false);
        eight.SetActive(true);
    }


    public void eight1()
    {
        wolfcounter++;
        eight.SetActive(false);
        nine.SetActive(true);
    }
    public void eight2()
    {
        catcounter++;
        eight.SetActive(false);
        nine.SetActive(true);
    }
    public void eight3()
    {
        mousecounter++;
        eight.SetActive(false);
        nine.SetActive(true);
    }
    public void eight4()
    {
        foxcounter++;
        eight.SetActive(false);
        nine.SetActive(true);
    }


    public void nine1()
    {
        catcounter++;
        nine.SetActive(false);
        ten.SetActive(true);
    }
    public void nine2()
    {
        mousecounter++;
        nine.SetActive(false);
        ten.SetActive(true);
    }
    public void nine3()
    {
        wolfcounter++;
        nine.SetActive(false);
        ten.SetActive(true);
    }
    public void nine4()
    {
        foxcounter++;
        nine.SetActive(false);
        ten.SetActive(true);
    }


    public void ten1()
    {
        wolfcounter++;
        ten.SetActive(false);
        eleven.SetActive(true);
    }
    public void ten2()
    {
        catcounter++;
        ten.SetActive(false);
        eleven.SetActive(true);
    }
    public void ten3()
    {
        mousecounter++;
        ten.SetActive(false);
        eleven.SetActive(true);
    }
    public void ten4()
    {
        foxcounter++;
        ten.SetActive(false);
        eleven.SetActive(true);
    }


    public void eleven1()
    {
        wolfcounter++;
        eleven.SetActive(false);
        twelve.SetActive(true);
    }
    public void eleven2()
    {
        foxcounter++;
        eleven.SetActive(false);
        twelve.SetActive(true);
    }
    public void eleven3()
    {
        catcounter++;
        eleven.SetActive(false);
        twelve.SetActive(true);
    }
    public void eleven4()
    {
        mousecounter++;
        eleven.SetActive(false);
        twelve.SetActive(true);
    }


    public void twelve1()
    {
        foxcounter++;
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }
    public void twelve2()
    {
        wolfcounter++;
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }
    public void twelve3()
    {
        mousecounter++;
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }
    public void twelve4()
    {
        catcounter++;
        twelve.SetActive(false);
        thirteen.SetActive(true);
    }


    public void trirteen1()
    {
        mousecounter++;
        thirteen.SetActive(false);
        fourteen.SetActive(true);
    }
    public void trirteen2()
    {
        catcounter++;
        thirteen.SetActive(false);
        fourteen.SetActive(true);
    }
    public void trirteen3()
    {
        foxcounter++;
        thirteen.SetActive(false);
        fourteen.SetActive(true);
    }
    public void trirteen4()
    {
        wolfcounter++;
        thirteen.SetActive(false);
        fourteen.SetActive(true);
    }


    public void fourteen1()
    {
        mousecounter++;
        fourteen.SetActive(false);
        fifthteen.SetActive(true);
    }
    public void fourteen2()
    {
        foxcounter++;
        fourteen.SetActive(false);
        fifthteen.SetActive(true);
    }
    public void fourteen3()
    {
        wolfcounter++;
        fourteen.SetActive(false);
        fifthteen.SetActive(true);
    }
    public void fourteen4()
    {
        catcounter++;
        fourteen.SetActive(false);
        fifthteen.SetActive(true);
    }


    public void fifthteen1()
    {
        wolfcounter++;
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }
    public void fifthteen2()
    {
        catcounter++;
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }
    public void fifthteen3()
    {
        mousecounter++;
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }
    public void fifthteen4()
    {
        foxcounter++;
        fifthteen.SetActive(false);
        sixteen.SetActive(true);
    }


    public void sixteen1()
    {
        foxcounter++;
        sixteen.SetActive(false);
        seventeen.SetActive(true);
    }
    public void sixteen2()
    {
        wolfcounter++;
        sixteen.SetActive(false);
        seventeen.SetActive(true);
    }
    public void sixteen3()
    {
        mousecounter++;
        sixteen.SetActive(false);
        seventeen.SetActive(true);
    }
    public void sixteen4()
    {
        catcounter++;
        sixteen.SetActive(false);
        seventeen.SetActive(true);
    }


    public void seventeen1()
    {
        mousecounter++;
        seventeen.SetActive(false);
        eighteen.SetActive(true);
    }
    public void seventeen2()
    {
        catcounter++;
        seventeen.SetActive(false);
        eighteen.SetActive(true);
    }
    public void seventeen3()
    {
        foxcounter++;
        seventeen.SetActive(false);
        eighteen.SetActive(true);
    }
    public void seventeen4()
    {
        wolfcounter++;
        seventeen.SetActive(false);
        eighteen.SetActive(true);
    }


    public void eighteen1()
    {
        mousecounter++;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }
    public void eighteen2()
    {
        foxcounter++;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }
    public void eighteen3()
    {
        wolfcounter++;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }
    public void eighteen4()
    {
        catcounter++;
        eighteen.SetActive(false);
        nineteen.SetActive(true);
    }


    public void nineteen1()
    {
        mousecounter++;
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }
    public void nineteen2()
    {
        foxcounter++;
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }
    public void nineteen3()
    {
        catcounter++;
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }
    public void nineteen4()
    {
        wolfcounter++;
        nineteen.SetActive(false);
        twenty.SetActive(true);
    }


    public void twenty1()
    {
        wolfcounter++;
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }
    public void twenty2()
    {
        foxcounter++;
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }
    public void twenty3()
    {
        catcounter++;
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }
    public void twenty4()
    {
        mousecounter++;
        twenty.SetActive(false);
        twentyone.SetActive(true);
    }


    public void twentyone1()
    {
        wolfcounter++;
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }
    public void twentyone2()
    {
        catcounter++;
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }
    public void twentyone3()
    {
        foxcounter++;
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }
    public void twentyone4()
    {
        mousecounter++;
        twentyone.SetActive(false);
        twentytwo.SetActive(true);
    }


    public void twentytwo1()
    {
        catcounter++;
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }
    public void twentytwo2()
    {
        foxcounter++;
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }
    public void twentytwo3()
    {
        mousecounter++;
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }
    public void twentytwo4()
    {
        wolfcounter++;
        twentytwo.SetActive(false);
        twentythree.SetActive(true);
    }


    public void twentythree1()
    {
        mousecounter++;
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }
    public void twentythree2()
    {
        foxcounter++;
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }
    public void twentythree3()
    {
        catcounter++;
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }
    public void twentythree4()
    {
        wolfcounter++;
        twentythree.SetActive(false);
        twentyfour.SetActive(true);
    }


    public void twentyfour1()
    {
        foxcounter++;
        twentyfour.SetActive(false);
        twentyfive.SetActive(true);
    }
    public void twentyfour2()
    {
        mousecounter++;
        twentyfour.SetActive(false);
        twentyfive.SetActive(true);
    }
    public void twentyfour3()
    {
        wolfcounter++;
        twentyfour.SetActive(false);
        twentyfive.SetActive(true);
    }
    public void twentyfour4()
    {
        catcounter++;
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

    private void counter()
    {   if(woman == 1)
        {
            //woman
            if (catcounter > foxcounter)
            {
                if (catcounter > wolfcounter)
                    if (catcounter > mousecounter) {
                        catgirl.SetActive(true);
                        wolfgirl.SetActive(false);
                        foxgirl.SetActive(false);
                        mousegirl.SetActive(false);
                        mouseboy.SetActive(false);
                        foxboy.SetActive(false);
                        wolfboy.SetActive(false);
                        catboy.SetActive(false);

                        catgirlres.SetActive(true);
                        wolfgirlres.SetActive(false);
                        foxgirlres.SetActive(false);
                        mousegirlres.SetActive(false);
                        mouseboyres.SetActive(false);
                        foxboyres.SetActive(false);
                        wolfboyres.SetActive(false);
                        catboyres.SetActive(false);

                    }

                        
            } else if (wolfcounter > catcounter)
            {
                if (wolfcounter > foxcounter)
                    if (wolfcounter > mousecounter)
                    {
                        catgirl.SetActive(false);
                        wolfgirl.SetActive(true);
                        foxgirl.SetActive(false);
                        mousegirl.SetActive(false);
                        mouseboy.SetActive(false);
                        foxboy.SetActive(false);
                        wolfboy.SetActive(false);
                        catboy.SetActive(false);

                        catgirlres.SetActive(false);
                        wolfgirlres.SetActive(true);
                        foxgirlres.SetActive(false);
                        mousegirlres.SetActive(false);
                        mouseboyres.SetActive(false);
                        foxboyres.SetActive(false);
                        wolfboyres.SetActive(false);
                        catboyres.SetActive(false);

                    }
            } else if (foxcounter > catcounter)
            {
                if (foxcounter > wolfcounter)
                    if (foxcounter > mousecounter)
                    {
                        catgirl.SetActive(false);
                        wolfgirl.SetActive(false);
                        foxgirl.SetActive(true);
                        mousegirl.SetActive(false);
                        mouseboy.SetActive(false);
                        foxboy.SetActive(false);
                        wolfboy.SetActive(false);
                        catboy.SetActive(false);

                        catgirlres.SetActive(false);
                        wolfgirlres.SetActive(false);
                        foxgirlres.SetActive(true);
                        mousegirlres.SetActive(false);
                        mouseboyres.SetActive(false);
                        foxboyres.SetActive(false);
                        wolfboyres.SetActive(false);
                        catboyres.SetActive(false);

                    }
            } else if (mousecounter > wolfcounter)
            {
                if (mousecounter > catcounter)
                    if (mousecounter > foxcounter)
                    {
                        catgirl.SetActive(false);
                        wolfgirl.SetActive(false);
                        foxgirl.SetActive(false);
                        mousegirl.SetActive(true);
                        mouseboy.SetActive(false);
                        foxboy.SetActive(false);
                        wolfboy.SetActive(false);
                        catboy.SetActive(false);

                        catgirlres.SetActive(false);
                        wolfgirlres.SetActive(false);
                        foxgirlres.SetActive(false);
                        mousegirlres.SetActive(true);
                        mouseboyres.SetActive(false);
                        foxboyres.SetActive(false);
                        wolfboyres.SetActive(false);
                        catboyres.SetActive(false);



                    }
            }

        }

        //man
        if (man == 1)
        {
            
            if (catcounter > foxcounter)
            {
                if (catcounter > wolfcounter)
                    if (catcounter > mousecounter)
                    {
                        catgirl.SetActive(false);
                        wolfgirl.SetActive(false);
                        foxgirl.SetActive(false);
                        mousegirl.SetActive(false);
                        mouseboy.SetActive(false);
                        foxboy.SetActive(false);
                        wolfboy.SetActive(false);
                        catboy.SetActive(true);

                        catgirlres.SetActive(false);
                        wolfgirlres.SetActive(false);
                        foxgirlres.SetActive(false);
                        mousegirlres.SetActive(false);
                        mouseboyres.SetActive(false);
                        foxboyres.SetActive(false);
                        wolfboyres.SetActive(false);
                        catboyres.SetActive(true);


                    }
            }
            else if (wolfcounter > catcounter)
            {
                if (wolfcounter > foxcounter)
                    if (wolfcounter > mousecounter)
                    {

                        catgirl.SetActive(false);
                        wolfgirl.SetActive(false);
                        foxgirl.SetActive(false);
                        mousegirl.SetActive(false);
                        mouseboy.SetActive(false);
                        foxboy.SetActive(false);
                        wolfboy.SetActive(true);
                        catboy.SetActive(false);

                        catgirlres.SetActive(false);
                        wolfgirlres.SetActive(false);
                        foxgirlres.SetActive(false);
                        mousegirlres.SetActive(false);
                        mouseboyres.SetActive(false);
                        foxboyres.SetActive(false);
                        wolfboyres.SetActive(true);
                        catboyres.SetActive(false);

                    }
            }
            else if (foxcounter > catcounter)
            {
                if (foxcounter > wolfcounter)
                    if (foxcounter > mousecounter)
                    {
                        catgirl.SetActive(false);
                        wolfgirl.SetActive(false);
                        foxgirl.SetActive(false);
                        mousegirl.SetActive(false);
                        mouseboy.SetActive(false);
                        foxboy.SetActive(true);
                        wolfboy.SetActive(false);
                        catboy.SetActive(false);

                        catgirlres.SetActive(false);
                        wolfgirlres.SetActive(false);
                        foxgirlres.SetActive(false);
                        mousegirlres.SetActive(false);
                        mouseboyres.SetActive(false);
                        foxboyres.SetActive(true);
                        wolfboyres.SetActive(false);
                        catboyres.SetActive(false);

                    }
            }
            else if (mousecounter > wolfcounter)
            {
                if (mousecounter > catcounter)
                    if (mousecounter > foxcounter)
                    {
                        catgirl.SetActive(false);
                        wolfgirl.SetActive(false);
                        foxgirl.SetActive(false);
                        mousegirl.SetActive(false);
                        mouseboy.SetActive(true);
                        foxboy.SetActive(false);
                        wolfboy.SetActive(false);
                        catboy.SetActive(false);

                        catgirlres.SetActive(false);
                        wolfgirlres.SetActive(false);
                        foxgirlres.SetActive(false);
                        mousegirlres.SetActive(false);
                        mouseboyres.SetActive(true);
                        foxboyres.SetActive(false);
                        wolfboyres.SetActive(false);
                        catboyres.SetActive(false);


                    }
            }

            }
       
        }
   
    }
