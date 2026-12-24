using System;
using System.Runtime.Versioning;
using Xunit;

namespace NVAPIWrapper.FacadeTests
{
    /// <summary>
    /// Facade tests for display helpers.
    /// </summary>
    [SupportedOSPlatform("windows")]
    [Collection("Passive")]
    [Trait("Category", "Passive")]
    public class NVAPIDisplayHelperFacadeTests
    {
        private readonly NVAPITestFixture _fixture;

        public NVAPIDisplayHelperFacadeTests(NVAPITestFixture fixture)
        {
            _fixture = fixture;
        }

        [SkippableFact]
        public void EnumAllDisplays_ShouldReturnArray()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Assert.NotNull(displays);
            Assert.InRange(displays.Length, 0, NVAPI.NVAPI_MAX_DISPLAYS);
        }

        [SkippableFact]
        public void GetPhysicalGpusFromDisplay_ShouldReturnArray()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var physicalGpus = displays[0].GetPhysicalGpusFromDisplay();
            Assert.NotNull(physicalGpus);
            Assert.InRange(physicalGpus.Length, 1, NVAPI.NVAPI_MAX_PHYSICAL_GPUS);
        }

        [SkippableFact]
        public void GetLogicalGpuFromDisplay_ShouldReturnHelper()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var logicalGpu = displays[0].GetLogicalGpuFromDisplay();
            Skip.If(logicalGpu == null, "Logical GPU not available for display.");
            Assert.NotNull(logicalGpu);
        }

        [SkippableFact]
        public void GetAssociatedNvidiaDisplayName_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var name = displays[0].GetAssociatedNvidiaDisplayName();
            Skip.If(string.IsNullOrWhiteSpace(name), "Display name not supported.");
            Assert.False(string.IsNullOrWhiteSpace(name));
        }

        [SkippableFact]
        public void GetAssociatedNvidiaDisplayHandle_ShouldReturnHelper()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var name = displays[0].GetAssociatedNvidiaDisplayName();
            Skip.If(string.IsNullOrWhiteSpace(name), "Display name not supported.");

            var handle = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].GetAssociatedNvidiaDisplayHandle(name!),
                "Associated display handle unsupported");

            Skip.If(handle == null, "Associated display handle not supported.");
            Assert.NotNull(handle);
        }

        [SkippableFact]
        public void GetAssociatedDisplayOutputId_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var outputId = displays[0].GetAssociatedDisplayOutputId();
            Skip.If(outputId == null, "Display output ID not supported.");
            Assert.True(outputId.HasValue);
        }

        [Fact]
        public void TvEnums_ShouldMatchNativeValues()
        {
            Assert.Equal(_NV_DISPLAY_TV_FORMAT.NV_DISPLAY_TV_FORMAT_SD_NTSCM, NVAPIDisplayTvEnums.Format.SdNtscM);
            Assert.Equal(_NV_DISPLAY_TV_FORMAT.NV_DISPLAY_TV_FORMAT_HD_1080p, NVAPIDisplayTvEnums.Format.Hd1080p);
            Assert.Equal(_NV_GPU_CONNECTOR_TYPE.NVAPI_GPU_CONNECTOR_TV_SVIDEO, NVAPIDisplayTvEnums.Connector.TvSVideo);
            Assert.Equal(_NV_GPU_CONNECTOR_TYPE.NVAPI_GPU_CONNECTOR_TV_HDTV_COMPONENT, NVAPIDisplayTvEnums.Connector.TvHdtvComponent);

            var dto = new NVAPIDisplayConfigAdvancedTargetDto(
                _NV_ROTATE.NV_ROTATE_0,
                _NV_SCALING.NV_SCALING_DEFAULT,
                0,
                false,
                false,
                false,
                false,
                NVAPIDisplayTvEnums.Connector.TvSVideo,
                NVAPIDisplayTvEnums.Format.SdNtscM,
                _NV_TIMING_OVERRIDE.NV_TIMING_OVERRIDE_AUTO,
                default);

            Assert.Equal(NVAPIDisplayTvEnums.Connector.TvSVideo, dto.Connector);
            Assert.Equal(NVAPIDisplayTvEnums.Format.SdNtscM, dto.TvFormat);
        }

        [SkippableFact]
        public void GetGpuAndOutputIdFromDisplayId_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = FacadeTestUtils.InvokeOrSkip(() => displays[0].GetGpuAndOutputIdFromDisplayId(), "GPU/output ID unsupported");
            Skip.If(info == null, "GPU/output ID not supported.");

            var dto = info.Value;
            Assert.NotNull(dto.PhysicalGpu);
            Assert.True(dto.Equals(dto));
            _ = dto.GetHashCode();
        }

        [SkippableFact]
        public void GetPhysicalGpuFromDisplayId_ShouldReturnHelper()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var physicalGpu = FacadeTestUtils.InvokeOrSkip(() => displays[0].GetPhysicalGpuFromDisplayId(), "Physical GPU lookup unsupported");
            Skip.If(physicalGpu == null, "Physical GPU lookup not supported.");
            Assert.NotNull(physicalGpu);
        }

        [SkippableFact]
        public void GetVBlankCounter_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var counter = displays[0].GetVBlankCounter();
            Skip.If(counter == null, "VBlank counter not supported.");
            Assert.True(counter.HasValue);
        }

        [SkippableFact]
        public void GetDisplayIdByDisplayName_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var displayId = displays[0].GetDisplayIdByDisplayName();
            Skip.If(displayId == null, "Display ID not supported.");
            Assert.True(displayId.HasValue);
        }

        [SkippableFact]
        public void GetGdiPrimaryDisplayId_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var displayId = displays[0].GetGdiPrimaryDisplayId();
            Skip.If(displayId == null, "GDI primary display ID not supported.");
            Assert.True(displayId.HasValue);
        }

        [SkippableFact]
        public void GetSupportedViews_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var views = displays[0].GetSupportedViews();
            Skip.If(views == null, "Supported views not available.");
            Assert.NotNull(views.Value.Views);
        }

        [SkippableFact]
        public void GetEdidData_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var edid = displays[0].GetEdidData();
            Skip.If(edid == null, "EDID data not supported.");
            Assert.Equal((int)edid.Value.SizeOfEdid, edid.Value.Data.Length);
        }

        [SkippableFact]
        public void GetTiming_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var config = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].GetDisplayConfig(),
                "Display config not available on this machine/driver");
            Skip.If(config == null || config.Value.Paths.Length == 0, "Display config not available.");

            var path = config.Value.Paths[0];
            Skip.If(!path.HasSourceModeInfo, "Source mode info not available.");
            Skip.If(path.Targets.Length == 0 || !path.Targets[0].HasDetails, "Target details not available.");

            var source = path.SourceModeInfo;
            var details = path.Targets[0].Details;
            Skip.If(details.RefreshRate1K == 0, "Refresh rate not available.");

            var input = new NVAPITimingInputDto(
                source.Resolution.width,
                source.Resolution.height,
                details.RefreshRate1K / 1000.0f,
                default,
                details.TimingOverride);

            var timing = displays[0].GetTiming(input);
            Skip.If(timing == null, "Timing not supported.");
            Assert.NotNull(timing);
        }

        [SkippableFact]
        public void GetMonitorCapabilities_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var caps = displays[0].GetMonitorCapabilities();
            Skip.If(caps == null, "Monitor capabilities not supported.");
            Assert.NotNull(caps);
        }

        [SkippableFact]
        public void GetMonitorColorCapabilities_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var caps = displays[0].GetMonitorColorCapabilities();
            Skip.If(caps == null, "Monitor color capabilities not supported.");
            Assert.NotNull(caps.Value.Capabilities);
        }

        [SkippableFact]
        public void GetDisplayPortInfo_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = displays[0].GetDisplayPortInfo();
            Skip.If(info == null, "DisplayPort info not supported.");
            Assert.NotNull(info);
        }

        [SkippableFact]
        public void GetHdmiSupportInfo_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = displays[0].GetHdmiSupportInfo();
            Skip.If(info == null, "HDMI support info not supported.");
            Assert.NotNull(info);
        }

        [SkippableFact]
        public void GetVrrInfo_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = displays[0].GetVrrInfo();
            Skip.If(info == null, "VRR info not supported.");
            Assert.NotNull(info);
        }

        [SkippableFact]
        public void GetAdaptiveSyncData_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var data = displays[0].GetAdaptiveSyncData();
            Skip.If(data == null, "Adaptive sync data not supported.");
            Assert.NotNull(data);
        }

        [SkippableFact]
        public void GetVirtualRefreshRateData_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var data = displays[0].GetVirtualRefreshRateData();
            Skip.If(data == null, "Virtual refresh rate data not supported.");
            Assert.NotNull(data);
        }

        [SkippableFact]
        public void GetPreferredStereoDisplay_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var display = displays[0].GetPreferredStereoDisplay();
            Skip.If(display == null, "Preferred stereo display not supported.");
            Assert.NotNull(display);
        }

        [SkippableFact]
        public void InfoFrameControl_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var data = NVAPIDisplayHelper.CreateInfoFrameData();
            data.cmd = (byte)NV_INFOFRAME_CMD.NV_INFOFRAME_CMD_GET_PROPERTY;
            data.type = (byte)NV_INFOFRAME_PROPERTY_TYPE.NV_INFOFRAME_PROPERTY_TYPE_UNKNOWN;

            NVAPIInfoFrameDataDto? result;
            try
            {
                result = FacadeTestUtils.InvokeOrSkip(
                    () => displays[0].InfoFrameControl(NVAPIInfoFrameDataDto.FromNative(data)),
                    "InfoFrame control unsupported");
            }
            catch (NVAPIException ex) when (ex.Status == _NvAPI_Status.NVAPI_INVALID_ARGUMENT)
            {
                Skip.If(true, $"InfoFrame control invalid argument: {ex.Status}");
                return;
            }

            Skip.If(result == null, "InfoFrame control not supported.");
            Assert.NotNull(result);
        }

        [SkippableFact]
        public void ColorControl_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var colorData = NVAPIDisplayHelper.CreateColorData();
            colorData.cmd = (byte)NV_COLOR_CMD.NV_COLOR_CMD_GET;

            var result = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].ColorControl(NVAPIDisplayColorDataDto.FromNative(colorData)),
                "Color control unsupported");

            Skip.If(result == null, "Color control not supported.");
            Assert.NotNull(result);
        }

        [SkippableFact]
        public void GetHdrCapabilities_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var caps = displays[0].GetHdrCapabilities();
            Skip.If(caps == null, "HDR capabilities not supported.");
            Assert.NotNull(caps);
        }

        [SkippableFact]
        public void HdrColorControl_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var caps = displays[0].GetHdrCapabilities();
            Skip.If(caps == null || !caps.Value.IsHdrSupported, "HDR not supported.");

            var hdrData = NVAPIDisplayHelper.CreateHdrColorData();
            hdrData.cmd = NV_HDR_CMD.NV_HDR_CMD_GET;

            var result = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].HdrColorControl(NVAPIHdrColorDataDto.FromNative(hdrData)),
                "HDR color control unsupported");

            Skip.If(result == null, "HDR color control not supported.");
            Assert.NotNull(result);
        }

        [SkippableFact]
        public void GetSourceColorSpace_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var colorSpace = displays[0].GetSourceColorSpace();
            Skip.If(colorSpace == null, "Source color space not supported.");
            Assert.True(colorSpace.HasValue);
        }

        [SkippableFact]
        public void GetSourceHdrMetadata_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var caps = displays[0].GetHdrCapabilities();
            Skip.If(caps == null || !caps.Value.IsHdrSupported, "HDR not supported.");

            var metadata = displays[0].GetSourceHdrMetadata();
            Skip.If(metadata == null, "Source HDR metadata not supported.");
            Assert.NotNull(metadata);
        }

        [SkippableFact]
        public void GetOutputMode_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var mode = displays[0].GetOutputMode();
            Skip.If(mode == null, "Output mode not supported.");
            Assert.True(mode.HasValue);
        }

        [SkippableFact]
        public void GetHdrToneMapping_ShouldReturnValue()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var caps = displays[0].GetHdrCapabilities();
            Skip.If(caps == null || !caps.Value.IsHdrSupported, "HDR not supported.");

            var method = displays[0].GetHdrToneMapping();
            Skip.If(method == null, "HDR tone mapping not supported.");
            Assert.True(method.HasValue);
        }

        [SkippableFact]
        public void GetColorimetry_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var colorimetry = displays[0].GetColorimetry();
            Skip.If(colorimetry == null, "Colorimetry not supported.");
            Assert.NotNull(colorimetry);
        }

        [SkippableFact]
        public void GetDisplayIdInfo_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = displays[0].GetDisplayIdInfo();
            Skip.If(info == null, "Display ID info not supported.");
            Assert.NotNull(info);
        }

        [SkippableFact]
        public void GetDisplayIdsFromTarget_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = displays[0].GetDisplayIdsFromTarget();
            Skip.If(info == null, "Display IDs from target not supported.");
            Assert.NotNull(info);
        }

        [SkippableFact]
        public void EnumCustomDisplay_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var custom = displays[0].EnumCustomDisplay(0);
            Skip.If(custom == null, "Custom display not supported.");
            Assert.NotNull(custom);
        }

        [SkippableFact]
        public void GetNvManagedDedicatedDisplays_ShouldReturnArray()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var managed = displays[0].GetNvManagedDedicatedDisplays();
            Assert.NotNull(managed);
            Assert.InRange(managed.Length, 0, NVAPI.NVAPI_MAX_DISPLAYS);
        }

        [SkippableFact]
        public void GetNvManagedDedicatedDisplayMetadata_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var displayId = displays[0].GetDisplayIdByDisplayName();
            Skip.If(displayId == null, "Display ID not supported.");

            var metadata = displays[0].GetNvManagedDedicatedDisplayMetadata(displayId.Value);
            Skip.If(metadata == null, "Managed dedicated display metadata not supported.");
            Assert.NotNull(metadata);
        }

        [SkippableFact]
        public void GetScanoutCompositionParameter_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var parameter = NV_GPU_SCANOUT_COMPOSITION_PARAMETER.NV_GPU_SCANOUT_COMPOSITION_PARAMETER_WARPING_RESAMPLING_METHOD;
            var info = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].GetScanoutCompositionParameter(parameter),
                "Scanout composition parameter unsupported");
            Skip.If(info == null, "Scanout composition parameter not supported.");

            var dto = info.Value;
            Assert.True(dto.Equals(dto));
            _ = dto.GetHashCode();
        }

        [SkippableFact]
        public void GetScanoutConfiguration_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].GetScanoutConfiguration(),
                "Scanout configuration unsupported");
            Skip.If(info == null, "Scanout configuration not supported.");

            var dto = info.Value;
            Assert.True(dto.Equals(dto));
            _ = dto.GetHashCode();
        }

        [SkippableFact]
        public void GetScanoutConfigurationEx_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].GetScanoutConfigurationEx(),
                "Scanout configuration ex unsupported");
            Skip.If(info == null, "Scanout configuration ex not supported.");

            var dto = info.Value;
            var native = dto.ToNative();
            Assert.Equal(NVAPI.NV_SCANOUT_INFORMATION_VER, native.version);
            Assert.True(dto.Equals(dto));
            _ = dto.GetHashCode();
        }

        [SkippableFact]
        public void GetScanoutIntensityState_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].GetScanoutIntensityState(),
                "Scanout intensity state unsupported");
            Skip.If(info == null, "Scanout intensity state not supported.");

            var dto = info.Value;
            var native = dto.ToNative();
            Assert.Equal(NVAPI.NV_SCANOUT_INTENSITY_STATE_VER, native.version);
            Assert.True(dto.Equals(dto));
            _ = dto.GetHashCode();
        }

        [SkippableFact]
        public void GetScanoutWarpingState_ShouldReturnDto()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var info = FacadeTestUtils.InvokeOrSkip(
                () => displays[0].GetScanoutWarpingState(),
                "Scanout warping state unsupported");
            Skip.If(info == null, "Scanout warping state not supported.");

            var dto = info.Value;
            var native = dto.ToNative();
            Assert.Equal(NVAPI.NV_SCANOUT_WARPING_STATE_VER, native.version);
            Assert.True(dto.Equals(dto));
            _ = dto.GetHashCode();
        }

        [Fact]
        public void NVAPITimingExtDto_RoundTrip_ShouldPreserveValues()
        {
            var dto = new NVAPITimingExtDto(0xABCD, 60, 60000, 0x100, 1, 0x200, "TestMode");
            var native = dto.ToNative();
            var roundTripped = NVAPITimingExtDto.FromNative(native);

            Assert.Equal(dto.Flag, roundTripped.Flag);
            Assert.Equal(dto.Rr, roundTripped.Rr);
            Assert.Equal(dto.Rrx1k, roundTripped.Rrx1k);
            Assert.Equal(dto.Aspect, roundTripped.Aspect);
            Assert.Equal(dto.Rep, roundTripped.Rep);
            Assert.Equal(dto.Status, roundTripped.Status);
            Assert.Equal(dto.Name, roundTripped.Name);
        }

        [Fact]
        public void NVAPITimingExtDto_Equality_ShouldWork()
        {
            var a = new NVAPITimingExtDto(1, 60, 60000, 0, 0, 0, "Mode");
            var b = new NVAPITimingExtDto(1, 60, 60000, 0, 0, 0, "Mode");
            var c = new NVAPITimingExtDto(2, 60, 60000, 0, 0, 0, "Mode");

            Assert.True(a.Equals(b));
            Assert.True(a == b);
            Assert.False(a == c);
            Assert.True(a != c);
            _ = a.GetHashCode();
        }

        [Fact]
        public void NVAPITimingDto_RoundTrip_ShouldPreserveValues()
        {
            var etc = new NVAPITimingExtDto(0, 60, 60000, 0, 0, 0, null);
            var dto = new NVAPITimingDto(1920, 0, 88, 44, 2200, 0, 1080, 0, 4, 5, 1125, 0, 0, 148500, etc);
            var native = dto.ToNative();
            var roundTripped = NVAPITimingDto.FromNative(native);

            Assert.Equal(dto.HVisible, roundTripped.HVisible);
            Assert.Equal(dto.HBorder, roundTripped.HBorder);
            Assert.Equal(dto.HFrontPorch, roundTripped.HFrontPorch);
            Assert.Equal(dto.HSyncWidth, roundTripped.HSyncWidth);
            Assert.Equal(dto.HTotal, roundTripped.HTotal);
            Assert.Equal(dto.HSyncPol, roundTripped.HSyncPol);
            Assert.Equal(dto.VVisible, roundTripped.VVisible);
            Assert.Equal(dto.VBorder, roundTripped.VBorder);
            Assert.Equal(dto.VFrontPorch, roundTripped.VFrontPorch);
            Assert.Equal(dto.VSyncWidth, roundTripped.VSyncWidth);
            Assert.Equal(dto.VTotal, roundTripped.VTotal);
            Assert.Equal(dto.VSyncPol, roundTripped.VSyncPol);
            Assert.Equal(dto.Interlaced, roundTripped.Interlaced);
            Assert.Equal(dto.Pclk, roundTripped.Pclk);
            Assert.Equal(dto.Etc, roundTripped.Etc);
        }

        [Fact]
        public void NVAPITimingDto_Equality_ShouldWork()
        {
            var etc = new NVAPITimingExtDto(0, 60, 60000, 0, 0, 0, null);
            var a = new NVAPITimingDto(1920, 0, 88, 44, 2200, 0, 1080, 0, 4, 5, 1125, 0, 0, 148500, etc);
            var b = new NVAPITimingDto(1920, 0, 88, 44, 2200, 0, 1080, 0, 4, 5, 1125, 0, 0, 148500, etc);
            var c = new NVAPITimingDto(1280, 0, 88, 44, 1650, 0, 720, 0, 5, 5, 750, 0, 0, 74250, etc);

            Assert.True(a.Equals(b));
            Assert.True(a == b);
            Assert.False(a == c);
            Assert.True(a != c);
            _ = a.GetHashCode();
        }

        [SkippableFact]
        public void GetTiming_ShouldReturnPopulatedTimingDtoFields()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var displays = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].EnumAllDisplays(),
                "Display enumeration not available on this machine/driver");
            Skip.If(displays.Length == 0, "No NVIDIA displays found.");

            var config = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].GetDisplayConfig(),
                "Display config not available on this machine/driver");
            Skip.If(config == null || config.Value.Paths.Length == 0, "Display config not available.");

            var path = config.Value.Paths[0];
            Skip.If(!path.HasSourceModeInfo, "Source mode info not available.");
            Skip.If(path.Targets.Length == 0 || !path.Targets[0].HasDetails, "Target details not available.");

            var source = path.SourceModeInfo;
            var details = path.Targets[0].Details;
            Skip.If(details.RefreshRate1K == 0, "Refresh rate not available.");

            var input = new NVAPITimingInputDto(
                source.Resolution.width,
                source.Resolution.height,
                details.RefreshRate1K / 1000.0f,
                default,
                details.TimingOverride);

            var timing = displays[0].GetTiming(input);
            Skip.If(timing == null, "Timing not supported.");

            Assert.True(timing.Value.HVisible > 0, "HVisible should be non-zero.");
            Assert.True(timing.Value.VVisible > 0, "VVisible should be non-zero.");
            Assert.True(timing.Value.Pclk > 0, "Pixel clock should be non-zero.");
            Assert.True(timing.Value.Equals(timing.Value));
            _ = timing.Value.GetHashCode();
        }

        [SkippableFact]
        public void DisplayConfig_AdvancedTarget_Timing_ShouldRoundTrip()
        {
            Skip.If(_fixture.ApiHelper == null, _fixture.SkipReason);

            var gpus = _fixture.ApiHelper.EnumeratePhysicalGpus();
            Skip.If(gpus.Length == 0, "No NVIDIA physical GPUs found.");

            var config = FacadeTestUtils.InvokeOrSkipDisplayDiscoveryUnavailable(
                () => gpus[0].GetDisplayConfig(),
                "Display config not available on this machine/driver");
            Skip.If(config == null || config.Value.Paths.Length == 0, "Display config not available.");

            var path = config.Value.Paths[0];
            Skip.If(path.Targets.Length == 0 || !path.Targets[0].HasDetails, "Target details not available.");

            var timing = path.Targets[0].Details.Timing;

            Assert.True(timing.Equals(timing));
            _ = timing.GetHashCode();
            var roundTripped = NVAPITimingDto.FromNative(timing.ToNative());
            Assert.Equal(timing, roundTripped);
        }
    }

    public class NVAPIMonitorColorCapabilitiesSerializationTests
    {
        [Fact]
        public void JsonNetRoundTrip_PreservesCapabilities()
        {
            var original = new NVAPIMonitorColorCapabilitiesDto(new[]
            {
                new _NV_MONITOR_COLOR_DATA { version = 42, colorFormat = _NV_DP_COLOR_FORMAT.NV_DP_COLOR_FORMAT_YCbCr422, backendBitDepths = _NV_DP_BPC.NV_DP_BPC_10 },
                new _NV_MONITOR_COLOR_DATA { version = 43, colorFormat = _NV_DP_COLOR_FORMAT.NV_DP_COLOR_FORMAT_YCbCr444, backendBitDepths = _NV_DP_BPC.NV_DP_BPC_12 }
            });
            var settings = new Newtonsoft.Json.JsonSerializerSettings
            {
                MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore,
                NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore,
                DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Populate,
                TypeNameHandling = Newtonsoft.Json.TypeNameHandling.Auto,
                ObjectCreationHandling = Newtonsoft.Json.ObjectCreationHandling.Replace
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(original, settings);
            var restored = Newtonsoft.Json.JsonConvert.DeserializeObject<NVAPIMonitorColorCapabilitiesDto>(json, settings);

            Assert.Equal(2, restored.Capabilities.Length);
            Assert.Equal(original, restored);
        }

        [Fact]
        public void SystemTextJsonRoundTrip_PreservesCapabilities()
        {
            var original = new NVAPIMonitorColorCapabilitiesDto(new[]
            {
                new _NV_MONITOR_COLOR_DATA { version = 42, colorFormat = _NV_DP_COLOR_FORMAT.NV_DP_COLOR_FORMAT_YCbCr422, backendBitDepths = _NV_DP_BPC.NV_DP_BPC_10 }
            });
            var options = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };

            string json = System.Text.Json.JsonSerializer.Serialize(original, options);
            var restored = System.Text.Json.JsonSerializer.Deserialize<NVAPIMonitorColorCapabilitiesDto>(json, options);

            Assert.Single(restored.Capabilities);
            Assert.Equal(original, restored);
        }
    }
}
