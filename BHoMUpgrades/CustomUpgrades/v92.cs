/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.oM.Versioning;
using System.Collections.Generic;
using System;
using System.Linq;

namespace BH.Upgraders
{
    [Upgrader(9, 2)]
    public static class v92
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [VersioningTarget("BH.oM.UI.SearchSettings")]
        public static Dictionary<string, object> UpgradeSearchSettings(Dictionary<string, object> oldVersion)
        {
            Dictionary<string, object> newVersion = new Dictionary<string, object>();
            newVersion["_t"] = "BH.oM.UI.SearchSettings";

            if (oldVersion.ContainsKey("BHoM_Guid"))
                newVersion["BHoM_Guid"] = oldVersion["BHoM_Guid"];

            List<string> excludedToolkits = new List<string>();
            IEnumerable<object> toolkits = oldVersion["Toolkits"] as IEnumerable<object>;
            if (toolkits != null)
            {
                foreach (Dictionary<string, object> toolkit in toolkits.OfType<Dictionary<string, object>>())
                {
                    if (toolkit.ContainsKey("Include") && (bool)toolkit["Include"] == false && toolkit.ContainsKey("Toolkit"))
                        excludedToolkits.Add(toolkit["Toolkit"].ToString());
                }
            }

            newVersion["ExcludedToolkits"] = excludedToolkits;
            return newVersion;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Tagging.AreaContextElement")]
        [VersioningTarget("BH.oM.Tagging.CurveContextElement")]
        [VersioningTarget("BH.oM.Tagging.OrthoContextElement")]
        [VersioningTarget("BH.oM.Tagging.PointContextElement")]
        public static Dictionary<string, object> UpgradeContextElement(Dictionary<string, object> oldVersion)
        {
            if (oldVersion == null)
                return null;

            Dictionary<string, object> newVersion = new Dictionary<string, object>(oldVersion);

            // VisibleCutPolylines became a required constructor parameter once the context elements were made immutable
            if (!newVersion.ContainsKey("VisibleCutPolylines"))
                newVersion["VisibleCutPolylines"] = new List<object>();

            return newVersion;
        }

        /***************************************************/
    }
}
