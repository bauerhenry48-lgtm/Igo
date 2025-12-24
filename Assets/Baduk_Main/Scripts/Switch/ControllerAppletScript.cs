using nn.hid;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GlobalInfo;

namespace IgoGame
{
    public class ControllerAppletScript
    {
        public static bool checkCorrect2PMode()
        {
            //NpadState npadState = new NpadState();
            NpadId[] id2P = { NpadId.No1, NpadId.No2 };
            NpadId npadId_1 = id2P[0];
            NpadStyle npadStyle_1 = Npad.GetStyleSet(npadId_1);
            NpadId npadId_2 = id2P[1];
            NpadStyle npadStyle_2 = Npad.GetStyleSet(npadId_2);
            //Npad.GetState(ref npadState, npadId_1, npadStyle_1);

            //System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            //stringBuilder.AppendFormat("{0}, {1}\n", npadId_1, npadStyle_1);
            //stringBuilder.AppendFormat("{0}, {1}\n", npadId_2, npadStyle_2);
            ////stringBuilder.AppendFormat("{0}, {1} ,{2},\n", npadId_1, npadStyle_1, npadState);
            ////stringBuilder.AppendFormat("{0}, {1} ,{2},\n", npadId_2, npadStyle_2, npadState);

            if (npadStyle_1 == NpadStyle.None || npadStyle_2 == NpadStyle.None)
            {
                return false;
            }
            if (npadStyle_1 == NpadStyle.FullKey)
            {
                if (npadStyle_2 != NpadStyle.JoyDual && npadStyle_2 != NpadStyle.FullKey)
                {
                    return false;
                }
            }
            if (npadStyle_1 == NpadStyle.JoyDual)
            {
                if (npadStyle_2 != NpadStyle.FullKey && npadStyle_2 != NpadStyle.JoyDual)
                {
                    return false;
                }
            }
            if (npadStyle_1 == NpadStyle.JoyLeft)
            {
                if (npadStyle_2 != NpadStyle.JoyRight)
                {
                    return false;
                }
            }
            if (npadStyle_1 == NpadStyle.JoyRight)
            {
                if (npadStyle_2 != NpadStyle.JoyLeft)
                {
                    return false;
                }
            }
            return true;
        }
        public static bool ShowControllerSupportApplet(int nPlayerCount)
        {
            if (Global.TEST_TOOL == Global.TEST_FUNC.AUTO_SCREEN)
            {
                if (nPlayerCount == 1)
                    Globals.applet_Mode = Applet_MODE.One_Mode;
                else
                    Globals.applet_Mode = Applet_MODE.Two_Mode;

                return true;
            }


            if (nPlayerCount == 1)
            {
                Npad.Initialize();
                NpadId[] npadIds = { NpadId.Handheld, NpadId.No1, };
                Npad.SetSupportedIdType(npadIds);
                NpadJoy.SetHoldType(NpadJoyHoldType.Horizontal);
                Npad.SetSupportedStyleSet(NpadStyle.FullKey | NpadStyle.Handheld | NpadStyle.JoyDual);

                ControllerSupportArg controllerArg = new ControllerSupportArg();
                controllerArg.SetDefault();

                controllerArg.enableTakeOverConnection = true;
                controllerArg.enableSingleMode = true;
                controllerArg.enableIdentificationColor = true;
                controllerArg.enableExplainText = false;

                controllerArg.playerCountMin = 1;
                controllerArg.playerCountMax = 1;

                nn.Result result = new nn.Result();
                result = ControllerSupport.Show(controllerArg);

                if (result.IsSuccess())
                    Globals.applet_Mode = Applet_MODE.One_Mode;

                return result.IsSuccess();
            }
            else
            {
                Npad.Initialize();
                NpadId[] npadIds = { NpadId.No1, NpadId.No2 };
                Npad.SetSupportedIdType(npadIds);
                NpadJoy.SetHoldType(NpadJoyHoldType.Horizontal);
                
                //Npad.SetSupportedStyleSet(NpadStyle.FullKey | NpadStyle.JoyDual |
                //                       NpadStyle.JoyLeft | NpadStyle.JoyRight);
                Npad.SetSupportedStyleSet(NpadStyle.JoyLeft | NpadStyle.JoyRight);

                ControllerSupportArg controllerArg = new ControllerSupportArg();
                controllerArg.SetDefault();

                controllerArg.enableTakeOverConnection = true;
                controllerArg.enableSingleMode = false;
                controllerArg.enableIdentificationColor = true;
                controllerArg.enableExplainText = false;
                controllerArg.enablePermitJoyDual = true;

                controllerArg.playerCountMin = 2;
                controllerArg.playerCountMax = 2;

                nn.Result result = new nn.Result();
                result = ControllerSupport.Show(controllerArg);
                
                if (result.IsSuccess())
                    Globals.applet_Mode = Applet_MODE.Two_Mode;

                return result.IsSuccess();
            }
        }
    }
}