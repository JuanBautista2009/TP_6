using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManagerCalculosPersonalizados : MonoBehaviour
{
    public TMP_InputField input_Num1;
    public TMP_InputField input_Num2;
    public TextMeshProUGUI txt_ResultadoSuma;
    public TextMeshProUGUI txt_ResultadoResta;
    public TextMeshProUGUI txt_ResultadoMultiplicacion;
    public TextMeshProUGUI txt_ResultadoDivision;
    float Num1;
    float Num2;

    void Start()
    {
       txt_ResultadoSuma.gameObject.SetActive(false); 
       txt_ResultadoResta.gameObject.SetActive(false); 
       txt_ResultadoMultiplicacion.gameObject.SetActive(false); 
       txt_ResultadoDivision.gameObject.SetActive(false); 
    }

    void Update()
    {
        
    }

    public void ShowOperationsResults(){
        Num1 = float.Parse(input_Num1.text);
        Num2 = float.Parse(input_Num2.text);

        txt_ResultadoSuma.gameObject.SetActive(true);
        txt_ResultadoResta.gameObject.SetActive(true);
        txt_ResultadoMultiplicacion.gameObject.SetActive(true);
        txt_ResultadoDivision.gameObject.SetActive(true);

        txt_ResultadoSuma.text = "El resultado de la suma entre " + Num1 + " y " + Num2 + " es: " + (Num1+Num2).ToString();
        txt_ResultadoResta.text = "El resultado de la resta entre " + Num1 + " y " + Num2 + " es: " + (Num1-Num2).ToString();
        txt_ResultadoMultiplicacion.text = "El resultado de la multiplicacion entre " + Num1 + " y " + Num2 + " es: " + (Num1*Num2).ToString();
        txt_ResultadoDivision.text = "El resultado de la division entre " + Num1 + " y " + Num2 + " es: " + (Num1/Num2).ToString();
    }
}
