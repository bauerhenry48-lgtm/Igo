/*--------------------------------------------------------------------------------*
  Copyright (C)Nintendo All rights reserved.

  These coded instructions, statements, and computer programs contain proprietary
  information of Nintendo and/or its licensed developers and are protected by
  national and international copyright laws. They may not be disclosed to third
  parties or copied or duplicated in any form, in whole or in part, without the
  prior written consent of Nintendo.

  The content herein is highly confidential and should be handled accordingly.
 *--------------------------------------------------------------------------------*/

#if UNITY_SWITCH || UNITY_EDITOR || NN_PLUGIN_ENABLE 
namespace nn.irsensor
{
    public static partial class IrCamera
    {
        public static readonly ErrorRange ResultIrsensorUnavailable = new ErrorRange(205, 110, 120);
        public static readonly ErrorRange ResultIrsensorUnconnected = new ErrorRange(205, 110, 111);
        public static readonly ErrorRange ResultIrsensorUnsupported = new ErrorRange(205, 111, 112);
        public static readonly ErrorRange ResultIrsensorNotReady = new ErrorRange(205, 120, 121);
        public static readonly ErrorRange ResultIrsensorDeviceError = new ErrorRange(205, 122, 140);
        public static readonly ErrorRange ResultIrsensorFirmwareCheckIncompleted = new ErrorRange(205, 150, 151);
    }
}
#endif
