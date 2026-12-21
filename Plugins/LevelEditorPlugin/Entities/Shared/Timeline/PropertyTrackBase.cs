using LevelEditorPlugin.Library;

using System;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "PropertyTrackBaseData")]
	public class PropertyTrackBase : SchematicPinTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "PropertyTrackBase";
		public virtual object CurrentValue => null;
		public string PropertyName => propertyName;

		protected string propertyName;

		public PropertyTrackBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			if (!GameProfile.IsGW1)
			{
				propertyName = FrostySdk.Utils.GetString(Data.TargetPinNameHash);
			}
		}
	}
}

