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
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BH.Upgraders
{
    [Upgrader(4, 0)]
    public static class v40
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [VersioningTarget("BH.oM.MEP.System.SectionProperties.WireSectionProperty")]
        [VersioningTarget("BH.oM.MEP.SectionProperties.WireSectionProperty")]
        public static Dictionary<string, object> UpgradeWireSectionProperty(Dictionary<string, object> oldVersion)
        {
            if (oldVersion == null)
                return null;

            Dictionary<string, object> newVersion = new Dictionary<string, object>(oldVersion);
            newVersion["_t"] = "BH.oM.MEP.System.SectionProperties.WireSectionProperty";

            if (newVersion.ContainsKey("ConductiveMaterial"))
                newVersion["ConductiveMaterial"] = ConvertIMEPMaterialToPhysicalMaterial(newVersion["ConductiveMaterial"] as Dictionary<string, object>);

            if (newVersion.ContainsKey("InsulationMaterial"))
                newVersion["InsulationMaterial"] = ConvertIMEPMaterialToPhysicalMaterial(newVersion["InsulationMaterial"] as Dictionary<string, object>);

            return newVersion;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.MEP.System.SectionProperties.PipeSectionProperty")]
        [VersioningTarget("BH.oM.MEP.SectionProperties.PipeSectionProperty")]
        public static Dictionary<string, object> UpgradePipeSectionProperty(Dictionary<string, object> oldVersion)
        {
            if (oldVersion == null)
                return null;

            Dictionary<string, object> newVersion = new Dictionary<string, object>(oldVersion);
            newVersion["_t"] = "BH.oM.MEP.System.SectionProperties.PipeSectionProperty";

            if (newVersion.ContainsKey("PipeMaterial"))
                newVersion["PipeMaterial"] = ConvertIMEPMaterialToPhysicalMaterial(newVersion["PipeMaterial"] as Dictionary<string, object>);

            if (newVersion.ContainsKey("InsulationMaterial"))
                newVersion["InsulationMaterial"] = ConvertIMEPMaterialToPhysicalMaterial(newVersion["InsulationMaterial"] as Dictionary<string, object>);

            return newVersion;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.MEP.System.SectionProperties.DuctSectionProperty")]
        [VersioningTarget("BH.oM.MEP.SectionProperties.DuctSectionProperty")]
        public static Dictionary<string, object> UpgradeDuctSectionProperty(Dictionary<string, object> oldVersion)
        {
            if (oldVersion == null)
                return null;

            Dictionary<string, object> newVersion = new Dictionary<string, object>(oldVersion);
            newVersion["_t"] = "BH.oM.MEP.System.SectionProperties.DuctSectionProperty";

            if (newVersion.ContainsKey("DuctMaterial"))
                newVersion["DuctMaterial"] = ConvertIMEPMaterialToPhysicalMaterial(newVersion["DuctMaterial"] as Dictionary<string, object>);

            if (newVersion.ContainsKey("InsulationMaterial"))
                newVersion["InsulationMaterial"] = ConvertIMEPMaterialToPhysicalMaterial(newVersion["InsulationMaterial"] as Dictionary<string, object>);

            if (newVersion.ContainsKey("LiningMaterial"))
                newVersion["LiningMaterial"] = ConvertIMEPMaterialToPhysicalMaterial(newVersion["LiningMaterial"] as Dictionary<string, object>);

            return newVersion;
        }

        /***************************************************/

        private static Dictionary<string, object> ConvertIMEPMaterialToPhysicalMaterial(Dictionary<string, object> mepMaterial)
        {
            if (mepMaterial == null)
                return null;

            if (mepMaterial.ContainsKey("_t") && (mepMaterial["_t"] as string) == "BH.oM.Physical.Materials.Material")
                return mepMaterial; //Already a physical material, doesn't need converting

            Dictionary<string, object> physicalMaterial = new Dictionary<string, object>();
            physicalMaterial.Add("_t", "BH.oM.Physical.Materials.Material");
            physicalMaterial.Add("Properties", new List<Dictionary<string, object>>() { mepMaterial });

            return physicalMaterial;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Geometry.BoundaryRepresentation")]
        public static Dictionary<string, object> UpgradeBoundaryRepresentation(Dictionary<string, object> oldVersion)
        {
            if (oldVersion == null)
                return null;

            Dictionary<string, object> newVersion = new Dictionary<string, object>(oldVersion);

            if (!newVersion.ContainsKey("Volume"))
                newVersion.Add("Volume", double.NaN);

            return newVersion;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Adapters.Revit.Parameters.RevitIdentifiers")]
        public static Dictionary<string, object> UpgradeRevitIdentifiers(Dictionary<string, object> oldVersion)
        {
            if (oldVersion == null)
                return null;

            Dictionary<string, object> newVersion = new Dictionary<string, object>(oldVersion);

            if (!newVersion.ContainsKey("OwnerViewId"))
                newVersion.Add("OwnerViewId", -1);

            if (!newVersion.ContainsKey("ParentElementId"))
                newVersion.Add("ParentElementId", -1);

            return newVersion;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Geometry.ShapeProfiles.TaperedProfile")]
        public static Dictionary<string, object> UpgradeTaperedProfile(Dictionary<string, object> taperedProfile)
        {
            if (taperedProfile == null)
                return null;

            Dictionary<string, object> newTaperedProfile = new Dictionary<string, object>(taperedProfile);
            newTaperedProfile["_t"] = newTaperedProfile["_t"].ToString().Replace("Geometry", "Spatial");

            object profiles;
            newTaperedProfile.TryGetValue("Profiles", out profiles);
            Dictionary<string, object> profileDict = profiles as Dictionary<string, object>;
            Dictionary<string, object> updateProfileDict = new Dictionary<string, object>();
            foreach(KeyValuePair<string, object> profilePair in profileDict)
            {
                Dictionary<string, object> profileObject = profilePair.Value as Dictionary<string, object>;
                profileObject["_t"] = profileObject["_t"].ToString().Replace("Geometry", "Spatial");
                updateProfileDict.Add(profilePair.Key, profileObject);
            }

            newTaperedProfile["Profiles"] = updateProfileDict;

            if (!newTaperedProfile.ContainsKey("InterpolationOrder"))
            {
                List<string> keys = new List<string>(profileDict.Keys);
                newTaperedProfile.Add("InterpolationOrder", Enumerable.Repeat(1, keys.Count - 1).ToList());
            }

            return newTaperedProfile;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Environment.Gains.Profile")]
        public static Dictionary<string, object> UpgradeProfile(Dictionary<string, object> profile)
        {
            if (profile == null)
                return null;

            Dictionary<string, object> newProfile = new Dictionary<string, object>(profile);
            newProfile["_t"] = newProfile["_t"].ToString().Replace("Gains", "SpaceCriteria");

            if (!newProfile["ProfileDay"].GetType().IsArray)
                newProfile["ProfileDay"] = new List<object> { profile["ProfileDay"] };

            return newProfile;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Environment.Elements.Space")]
        public static Dictionary<string, object> UpgradeSpace(Dictionary<string, object> space)
        {
            if (space == null || !space.ContainsKey("LightingGain") || 
                !space.ContainsKey("EquipmentGain") || !space.ContainsKey("PeopleGain") || 
                !space.ContainsKey("Infiltration") || !space.ContainsKey("Infiltration") || 
                !space.ContainsKey("Ventilation") || !space.ContainsKey("Exhaust"))
                return null;

            Dictionary<string, object> newSpace = new Dictionary<string, object>(space);

            foreach (Dictionary<string, object> prop in space.Values.OfType <Dictionary<string, object>>())
            {
                if (prop.ContainsKey("_t"))
                {
                    string t = prop["_t"] as string;
                    prop["_t"] = t.Replace("BH.oM.Environment.Gains", "BH.oM.Environment.SpaceCriteria")
                                  .Replace("BH.oM.Environment.Ventilation", "BH.oM.Environment.SpaceCriteria");
                }

                if (prop.ContainsKey("Profile"))
                    prop["Profile"] = UpgradeProfile(prop["Profile"] as Dictionary<string, object>);
            }

            List<string> propToFix = new List<string> { "LightingGain", "EquipmentGain", "PeopleGain", "Infiltration", "Ventilation", "Exhaust" };
            foreach (string prop in propToFix)
            {
                if (!space[prop].GetType().IsArray)
                    newSpace[prop] = new List<object> { space[prop] };
            }

            return newSpace;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Structure.MaterialFragments.Aluminium")]
        [VersioningTarget("BH.oM.Structure.MaterialFragments.Concrete")]
        [VersioningTarget("BH.oM.Structure.MaterialFragments.GenericIsotropicMaterial")]
        [VersioningTarget("BH.oM.Structure.MaterialFragments.GenericOrthotropicMaterial")]
        [VersioningTarget("BH.oM.Structure.MaterialFragments.IMaterialFragment")]
        [VersioningTarget("BH.oM.Structure.MaterialFragments.Steel")]
        [VersioningTarget("BH.oM.Structure.MaterialFragments.Timber")]
        public static Dictionary<string, object> UpgradeMaterialFragment(Dictionary<string, object> materialFragment)
        {
            if (materialFragment == null)
                return null;

            Dictionary<string, object> newMaterialFragment = new Dictionary<string, object>(materialFragment);

            if (newMaterialFragment.ContainsKey("EmbodiedCarbon"))
                newMaterialFragment.Remove("EmbodiedCarbon");

            return newMaterialFragment;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Adapters.Revit.FamilyLibrary")]
        public static Dictionary<string, object> UpgradeFamilyLibrary(Dictionary<string, object> familyLibrary)
        {
            if (familyLibrary == null)
                return null;

            Dictionary<string, object> newFamilyLibrary = new Dictionary<string, object>(familyLibrary);

            if (newFamilyLibrary.ContainsKey("Dictionary"))
                newFamilyLibrary.Remove("Dictionary");
            
            return newFamilyLibrary;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.MEP.Elements.Node")]
        public static Dictionary<string, object> UpgradeMEPNode(Dictionary<string, object> node)
        {
            if (node == null || !node.ContainsKey("Position"))
                return null;

            return node["Position"] as Dictionary<string, object>;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.MEP.Elements.CableTray")]
        [VersioningTarget("BH.oM.MEP.Elements.Duct")]
        [VersioningTarget("BH.oM.MEP.Elements.Pipe")]
        [VersioningTarget("BH.oM.MEP.Elements.WireSegment")]
        public static Dictionary<string, object> UpgradeMEPNodeHolder(Dictionary<string, object> element)
        {
            if (element == null)
                return null;

            // Replace the nodes by their position here rather than letting UpgradeMEPNode handle them on their own,
            // as the BHoM properties of the node would then be copied over to the point it is upgraded to.
            // This custom upgrader replaces the type and property renames defined in v40.json for those types.
            Dictionary<string, object> newElement = new Dictionary<string, object>(element);
            newElement["_t"] = newElement["_t"].ToString().Replace("BH.oM.MEP.Elements", "BH.oM.MEP.System");

            ReplaceNodeByPoint(newElement, "StartNode", "StartPoint");
            ReplaceNodeByPoint(newElement, "EndNode", "EndPoint");

            return newElement;
        }

        /***************************************************/

        private static void ReplaceNodeByPoint(Dictionary<string, object> element, string nodeProperty, string pointProperty)
        {
            if (!element.ContainsKey(nodeProperty))
                return;

            Dictionary<string, object> node = element[nodeProperty] as Dictionary<string, object>;
            element.Remove(nodeProperty);
            element[pointProperty] = UpgradeMEPNode(node);
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Diffing.DiffConfig")]
        public static Dictionary<string, object> UpgradeDiffConfig(Dictionary<string, object> config)
        {
            if (config == null)
                return null;

            Dictionary<string, object> newConfig = new Dictionary<string, object> { { "_t", "BH.oM.Diffing.DiffingConfig" } };
            if (config.ContainsKey("EnablePropertyDiffing"))
                newConfig["EnablePropertyDiffing"] = config["EnablePropertyDiffing"];
            if (config.ContainsKey("MaxPropertyDifferences"))
                newConfig["MaxPropertyDifferences"] = config["MaxPropertyDifferences"];
            if (config.ContainsKey("StoreUnchangedObjects"))
                newConfig["IncludeUnchangedObjects"] = config["StoreUnchangedObjects"];

            Dictionary<string, object> comparison = new Dictionary<string, object> { { "_t", "BH.oM.Base.ComparisonConfig" } };
            if (config.ContainsKey("NumericTolerance"))
                comparison["NumericTolerance"] = config["NumericTolerance"];
            if (config.ContainsKey("PropertiesToConsider"))
                comparison["PropertiesToConsider"] = config["PropertiesToConsider"];
            if (config.ContainsKey("PropertiesToIgnore"))
                comparison["PropertyExceptions"] = config["PropertiesToIgnore"];
            if (config.ContainsKey("CustomDataToIgnore"))
                comparison["CustomdataKeysExceptions"] = config["CustomDataToIgnore"];
            newConfig["ComparisonConfig"] = comparison;

            return newConfig;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Diffing.HashFragment")]
        public static Dictionary<string, object> UpgradeHashFragment(Dictionary<string, object> hash)
        {
            if (hash == null)
                return null;

            Dictionary<string, object> newHash = new Dictionary<string, object> { { "_t", "BH.oM.Base.HashFragment" } };
            if (hash.ContainsKey("CurrentHash"))
                newHash["Hash"] = hash["CurrentHash"];

            return newHash;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Adapters.Filing.PushConfig")]
        public static Dictionary<string, object> UpgradeFilingPushConfig(Dictionary<string, object> config)
        {
            if (config == null)
                return null;

            Dictionary<string, object> newConfig = new Dictionary<string, object>(config);
            newConfig["_t"] = "BH.oM.Adapters.File.PushConfig";

            if (config.ContainsKey("DiffConfig"))
                newConfig["DiffingConfig"] = config["DiffConfig"];
            newConfig.Remove("DiffConfig");

            newConfig.Remove("DefaultFilePath");
            newConfig.Remove("AppendContent");

            return newConfig;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Graphics.RenderMeshOptions")]
        public static Dictionary<string, object> UpgradeRenderMeshOptions(Dictionary<string, object> options)
        {
            if (options == null)
                return null;

            Dictionary<string, object> newOptions = new Dictionary<string, object>(options);
            newOptions.Remove("CustomRendermeshKey");

            return newOptions;
        }

        /***************************************************/

        [VersioningTarget("BH.oM.Adapters.Revit.Elements.ViewPlan")]
        public static Dictionary<string, object> UpgradeViewPlan(Dictionary<string, object> plan)
        {
            if (plan == null)
                return null;

            Dictionary<string, object> newPlan = new Dictionary<string, object>(plan);
            newPlan.Remove("IsTemplate");

            return newPlan;
        }

        /***************************************************/
    }
}






