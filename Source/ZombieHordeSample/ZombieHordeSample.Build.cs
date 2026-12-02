// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class ZombieHordeSample : ModuleRules
{
	public ZombieHordeSample(ReadOnlyTargetRules Target) : base(Target)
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
			"ZombieHordeSample",
			"ZombieHordeSample/Variant_Platforming",
			"ZombieHordeSample/Variant_Platforming/Animation",
			"ZombieHordeSample/Variant_Combat",
			"ZombieHordeSample/Variant_Combat/AI",
			"ZombieHordeSample/Variant_Combat/Animation",
			"ZombieHordeSample/Variant_Combat/Gameplay",
			"ZombieHordeSample/Variant_Combat/Interfaces",
			"ZombieHordeSample/Variant_Combat/UI",
			"ZombieHordeSample/Variant_SideScrolling",
			"ZombieHordeSample/Variant_SideScrolling/AI",
			"ZombieHordeSample/Variant_SideScrolling/Gameplay",
			"ZombieHordeSample/Variant_SideScrolling/Interfaces",
			"ZombieHordeSample/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
