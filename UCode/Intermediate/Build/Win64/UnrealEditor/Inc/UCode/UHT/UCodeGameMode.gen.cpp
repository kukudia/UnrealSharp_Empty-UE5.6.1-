// Copyright Epic Games, Inc. All Rights Reserved.
/*===========================================================================
	Generated code exported from UnrealHeaderTool.
	DO NOT modify this manually! Edit the corresponding .h files instead!
===========================================================================*/

#include "UObject/GeneratedCppIncludes.h"
#include "UCodeGameMode.h"

PRAGMA_DISABLE_DEPRECATION_WARNINGS

void EmptyLinkFunctionForGeneratedCodeUCodeGameMode() {}

// ********** Begin Cross Module References ********************************************************
ENGINE_API UClass* Z_Construct_UClass_AGameModeBase();
UCODE_API UClass* Z_Construct_UClass_AUCodeGameMode();
UCODE_API UClass* Z_Construct_UClass_AUCodeGameMode_NoRegister();
UPackage* Z_Construct_UPackage__Script_UCode();
// ********** End Cross Module References **********************************************************

// ********** Begin Class AUCodeGameMode ***********************************************************
void AUCodeGameMode::StaticRegisterNativesAUCodeGameMode()
{
}
FClassRegistrationInfo Z_Registration_Info_UClass_AUCodeGameMode;
UClass* AUCodeGameMode::GetPrivateStaticClass()
{
	using TClass = AUCodeGameMode;
	if (!Z_Registration_Info_UClass_AUCodeGameMode.InnerSingleton)
	{
		GetPrivateStaticClassBody(
			StaticPackage(),
			TEXT("UCodeGameMode"),
			Z_Registration_Info_UClass_AUCodeGameMode.InnerSingleton,
			StaticRegisterNativesAUCodeGameMode,
			sizeof(TClass),
			alignof(TClass),
			TClass::StaticClassFlags,
			TClass::StaticClassCastFlags(),
			TClass::StaticConfigName(),
			(UClass::ClassConstructorType)InternalConstructor<TClass>,
			(UClass::ClassVTableHelperCtorCallerType)InternalVTableHelperCtorCaller<TClass>,
			UOBJECT_CPPCLASS_STATICFUNCTIONS_FORCLASS(TClass),
			&TClass::Super::StaticClass,
			&TClass::WithinClass::StaticClass
		);
	}
	return Z_Registration_Info_UClass_AUCodeGameMode.InnerSingleton;
}
UClass* Z_Construct_UClass_AUCodeGameMode_NoRegister()
{
	return AUCodeGameMode::GetPrivateStaticClass();
}
struct Z_Construct_UClass_AUCodeGameMode_Statics
{
#if WITH_METADATA
	static constexpr UECodeGen_Private::FMetaDataPairParam Class_MetaDataParams[] = {
#if !UE_BUILD_SHIPPING
		{ "Comment", "/**\n *  Simple GameMode for a third person game\n */" },
#endif
		{ "HideCategories", "Info Rendering MovementReplication Replication Actor Input Movement Collision Rendering HLOD WorldPartition DataLayers Transformation" },
		{ "IncludePath", "UCodeGameMode.h" },
		{ "ModuleRelativePath", "UCodeGameMode.h" },
		{ "ShowCategories", "Input|MouseInput Input|TouchInput" },
#if !UE_BUILD_SHIPPING
		{ "ToolTip", "Simple GameMode for a third person game" },
#endif
	};
#endif // WITH_METADATA
	static UObject* (*const DependentSingletons[])();
	static constexpr FCppClassTypeInfoStatic StaticCppClassTypeInfo = {
		TCppClassTypeTraits<AUCodeGameMode>::IsAbstract,
	};
	static const UECodeGen_Private::FClassParams ClassParams;
};
UObject* (*const Z_Construct_UClass_AUCodeGameMode_Statics::DependentSingletons[])() = {
	(UObject* (*)())Z_Construct_UClass_AGameModeBase,
	(UObject* (*)())Z_Construct_UPackage__Script_UCode,
};
static_assert(UE_ARRAY_COUNT(Z_Construct_UClass_AUCodeGameMode_Statics::DependentSingletons) < 16);
const UECodeGen_Private::FClassParams Z_Construct_UClass_AUCodeGameMode_Statics::ClassParams = {
	&AUCodeGameMode::StaticClass,
	"Game",
	&StaticCppClassTypeInfo,
	DependentSingletons,
	nullptr,
	nullptr,
	nullptr,
	UE_ARRAY_COUNT(DependentSingletons),
	0,
	0,
	0,
	0x008003ADu,
	METADATA_PARAMS(UE_ARRAY_COUNT(Z_Construct_UClass_AUCodeGameMode_Statics::Class_MetaDataParams), Z_Construct_UClass_AUCodeGameMode_Statics::Class_MetaDataParams)
};
UClass* Z_Construct_UClass_AUCodeGameMode()
{
	if (!Z_Registration_Info_UClass_AUCodeGameMode.OuterSingleton)
	{
		UECodeGen_Private::ConstructUClass(Z_Registration_Info_UClass_AUCodeGameMode.OuterSingleton, Z_Construct_UClass_AUCodeGameMode_Statics::ClassParams);
	}
	return Z_Registration_Info_UClass_AUCodeGameMode.OuterSingleton;
}
DEFINE_VTABLE_PTR_HELPER_CTOR(AUCodeGameMode);
AUCodeGameMode::~AUCodeGameMode() {}
// ********** End Class AUCodeGameMode *************************************************************

// ********** Begin Registration *******************************************************************
struct Z_CompiledInDeferFile_FID_UCode_Source_UCode_UCodeGameMode_h__Script_UCode_Statics
{
	static constexpr FClassRegisterCompiledInInfo ClassInfo[] = {
		{ Z_Construct_UClass_AUCodeGameMode, AUCodeGameMode::StaticClass, TEXT("AUCodeGameMode"), &Z_Registration_Info_UClass_AUCodeGameMode, CONSTRUCT_RELOAD_VERSION_INFO(FClassReloadVersionInfo, sizeof(AUCodeGameMode), 3601811606U) },
	};
};
static FRegisterCompiledInInfo Z_CompiledInDeferFile_FID_UCode_Source_UCode_UCodeGameMode_h__Script_UCode_483609024(TEXT("/Script/UCode"),
	Z_CompiledInDeferFile_FID_UCode_Source_UCode_UCodeGameMode_h__Script_UCode_Statics::ClassInfo, UE_ARRAY_COUNT(Z_CompiledInDeferFile_FID_UCode_Source_UCode_UCodeGameMode_h__Script_UCode_Statics::ClassInfo),
	nullptr, 0,
	nullptr, 0);
// ********** End Registration *********************************************************************

PRAGMA_ENABLE_DEPRECATION_WARNINGS
