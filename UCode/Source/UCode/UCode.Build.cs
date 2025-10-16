// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class UCode : ModuleRules
{
	public UCode(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"UCode",
			"UCode/Variant_Platforming",
			"UCode/Variant_Platforming/Animation",
			"UCode/Variant_Combat",
			"UCode/Variant_Combat/AI",
			"UCode/Variant_Combat/Animation",
			"UCode/Variant_Combat/Gameplay",
			"UCode/Variant_Combat/Interfaces",
			"UCode/Variant_Combat/UI",
			"UCode/Variant_SideScrolling",
			"UCode/Variant_SideScrolling/AI",
			"UCode/Variant_SideScrolling/Gameplay",
			"UCode/Variant_SideScrolling/Interfaces",
			"UCode/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
