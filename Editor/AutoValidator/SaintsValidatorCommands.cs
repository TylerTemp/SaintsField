#if SAINTSFIELD_UNITY_PIPELINE
using System.Collections.Generic;
using Unity.Pipeline.Commands;

namespace SaintsField.Editor.AutoValidator
{
    internal static class SaintsValidatorCommands
    {
        [CliCommand("saintsfield", "validate_opened_scenes", "Validate all currently loaded scenes.")]
        public static ExitCode ValidateOpenedScenes(CommandContext cmd)
        {
            return Write(cmd, SaintsValidator.ValidateOpenedScenes());
        }

        [CliCommand("saintsfield", "validate_build_scenes", "Validate enabled build scenes.")]
        public static ExitCode ValidateBuildScenes(CommandContext cmd)
        {
            return Write(cmd, SaintsValidator.ValidateBuildScenes());
        }

#if SAINTSFIELD_ADDRESSABLE
        [CliCommand("saintsfield", "validate_addressable_assets", "Validate Addressable assets excluding scenes.")]
        public static ExitCode ValidateAddressableAssets(CommandContext cmd)
        {
            return Write(cmd, SaintsValidator.ValidateAddressableAssets());
        }

        [CliCommand("saintsfield", "validate_addressable_scenes", "Validate Addressable scenes.")]
        public static ExitCode ValidateAddressableScenes(CommandContext cmd)
        {
            return Write(cmd, SaintsValidator.ValidateAddressableScenes());
        }
#endif

        [CliCommand("saintsfield", "validate_by_global_id", "Validate an asset or loaded scene object by GlobalObjectId.")]
        public static ExitCode ValidateByGlobalId(CommandContext cmd,
            [CliArg("global_id", "Unity GlobalObjectId.", Required = true)] string globalId)
        {
            return Write(cmd, SaintsValidator.ValidateByGlobalId(globalId));
        }

        [CliCommand("saintsfield", "validate_by_config", "Validate one AutoValidatorTargets asset or merge all configs.")]
        public static ExitCode ValidateByConfig(CommandContext cmd,
            [CliArg("path", "Project-relative path to an AutoValidatorTargets asset.")] string path = null)
        {
            return Write(cmd, SaintsValidator.ValidateByConfig(path));
        }

        private static ExitCode Write(CommandContext cmd, IEnumerable<ValidationResult> results)
        {
            foreach (ValidationResult result in results)
            {
                cmd.CancellationToken.ThrowIfCancellationRequested();
                cmd.Result.WriteRecord(result);
            }
            return ExitCode.Success;
        }
    }
}
#endif
