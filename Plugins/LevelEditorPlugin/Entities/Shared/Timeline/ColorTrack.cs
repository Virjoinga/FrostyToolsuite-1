using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ColorTrackData")]
	public class ColorTrack : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "ColorTrack";
		public override string Icon => "Images/Tracks/ColorTrack.png";

		protected dynamic currentValue;

		protected Property<dynamic> sourceProperty;
		protected Property<dynamic> targetProperty;

		public ColorTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			if (Data.ExposePins)
			{
				if (Data.SourcePinId != 0)
				{
					sourceProperty = new Property<dynamic>(owningTimeline, Data.SourcePinId, EbxHelper.Create("Vec4")).WithEbxType("Vec4");
				}
				if (Data.TargetPinId != 0)
				{
					targetProperty = new Property<dynamic>(owningTimeline, Data.TargetPinId, EbxHelper.Create("Vec4")).WithEbxType("Vec4");
				}
			}
		}

		public override void Update(float elapsedTime)
		{
			int index = -1;
			for (int i = 0; i < Data.Keyframes.Count; i++)
			{
				if (elapsedTime >= Data.Keyframes[i].Time)
				{
					index = i;
				}
			}

			if (index + 1 >= Data.Keyframes.Count)
			{
				currentValue = Data.Keyframes[index].RGBColor;
			}
			else if (index == -1)
			{
				currentValue = Data.Keyframes[0].RGBColor;
			}
			else
			{
				dynamic prevValue = Data.Keyframes[index].RGBColor;
				dynamic nextValue = Data.Keyframes[index + 1].RGBColor;
				float prevTime = Data.Keyframes[index].Time;
				float nextTime = Data.Keyframes[index + 1].Time;

				currentValue = EbxHelper.Create("Vec4");
				currentValue.x = float.Lerp(prevValue.x, nextValue.x, (elapsedTime - prevTime) / (nextTime - prevTime));
				currentValue.y = float.Lerp(prevValue.y, nextValue.y, (elapsedTime - prevTime) / (nextTime - prevTime));
				currentValue.z = float.Lerp(prevValue.z, nextValue.z, (elapsedTime - prevTime) / (nextTime - prevTime));
				currentValue.w = float.Lerp(prevValue.w, nextValue.w, (elapsedTime - prevTime) / (nextTime - prevTime));
			}

			if (sourceProperty != null)
			{
				sourceProperty.Value = currentValue;
			}
		}
	}
}

