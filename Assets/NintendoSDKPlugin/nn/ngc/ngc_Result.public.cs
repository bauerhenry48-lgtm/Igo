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
namespace nn.ngc
{
    public static partial class Ngc
    {
        public static readonly ErrorRange ResultNotInitialized = new ErrorRange(146, 1, 2);
        public static readonly ErrorRange ResultAlreadyInitialized = new ErrorRange(146, 2, 3);
        public static readonly ErrorRange ResultInvalidPointer = new ErrorRange(146, 3, 4);
        public static readonly ErrorRange ResultInvalidSize = new ErrorRange(146, 4, 5);
    }
}
#endif